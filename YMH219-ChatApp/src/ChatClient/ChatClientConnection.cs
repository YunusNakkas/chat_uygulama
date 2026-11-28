using System.Net.Sockets;
using ChatCommon;

namespace ChatClient;

/// <summary>
/// İstemcinin sunucuyla olan TCP bağlantısını yöneten sınıf.
/// Bağlanma, mesaj gönderme/alma ve bağlantıyı kesme işlemlerini içerir.
/// Arayüzden bağımsızdır; gelen veriler olaylarla (event) bildirilir.
/// </summary>
public sealed class ChatClientConnection
{
    private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(5);

    private MessageChannel? _channel;
    private CancellationTokenSource? _cts;
    private bool _userRequestedDisconnect;

    /// <summary>Sohbet/özel/sistem mesajı alındığında tetiklenir.</summary>
    public event Action<ChatMessage>? MessageReceived;

    /// <summary>Sunucu yeni çevrimiçi kullanıcı listesini gönderdiğinde tetiklenir.</summary>
    public event Action<IReadOnlyList<string>>? UserListReceived;

    /// <summary>Bağlantı kapandığında tetiklenir (parametre: sebep açıklaması).</summary>
    public event Action<string>? Disconnected;

    public string UserName { get; private set; } = string.Empty;
    public bool IsConnected => _channel?.IsConnected == true;

    /// <summary>
    /// Sunucuya bağlanır ve kullanıcı adıyla katılım isteği gönderir.
    /// Sunucu isteği reddederse <see cref="InvalidOperationException"/> fırlatır.
    /// </summary>
    /// <returns>Sunucunun karşılama mesajı.</returns>
    public async Task<ChatMessage> ConnectAsync(string host, int port, string userName)
    {
        if (IsConnected)
            throw new InvalidOperationException("Zaten bağlısınız.");

        var tcp = new TcpClient();
        using (var timeout = new CancellationTokenSource(ConnectTimeout))
        {
            try
            {
                await tcp.ConnectAsync(host, port, timeout.Token);
            }
            catch (OperationCanceledException)
            {
                tcp.Dispose();
                throw new TimeoutException($"Sunucuya {ConnectTimeout.TotalSeconds:0} saniye içinde bağlanılamadı.");
            }
            catch
            {
                tcp.Dispose();
                throw;
            }
        }

        var channel = new MessageChannel(tcp);
        try
        {
            await channel.SendAsync(new ChatMessage(MessageType.Join, userName));

            // Sunucudan katılım yanıtını bekle
            using var timeout = new CancellationTokenSource(ConnectTimeout);
            ChatMessage? reply = await channel.ReadAsync(timeout.Token);

            if (reply is null)
                throw new IOException("Sunucu bağlantıyı kapattı.");
            if (reply.Type == MessageType.JoinRejected)
                throw new InvalidOperationException(reply.Text ?? "Sunucu katılım isteğini reddetti.");
            if (reply.Type != MessageType.JoinAccepted)
                throw new IOException("Sunucudan beklenmeyen yanıt alındı.");

            _channel = channel;
            _cts = new CancellationTokenSource();
            _userRequestedDisconnect = false;
            UserName = userName;

            _ = ReceiveLoopAsync(channel, _cts.Token);
            return reply;
        }
        catch (OperationCanceledException)
        {
            channel.Dispose();
            throw new TimeoutException("Sunucu katılım isteğine yanıt vermedi.");
        }
        catch
        {
            channel.Dispose();
            throw;
        }
    }

    /// <summary>Odaya (herkese) mesaj gönderir.</summary>
    public Task SendChatAsync(string text) =>
        SendAsync(new ChatMessage(MessageType.Chat, UserName, text));

    /// <summary>Belirtilen kullanıcıya özel mesaj gönderir.</summary>
    public Task SendPrivateAsync(string recipient, string text) =>
        SendAsync(new ChatMessage(MessageType.Private, UserName, text, recipient));

    private async Task SendAsync(ChatMessage message)
    {
        if (_channel is null || !IsConnected)
            throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");

        await _channel.SendAsync(message);
    }

    /// <summary>Sunucuya ayrılma bildirimi gönderir ve bağlantıyı kapatır.</summary>
    public async Task DisconnectAsync()
    {
        MessageChannel? channel = _channel;
        if (channel is null) return;

        _userRequestedDisconnect = true;
        try
        {
            await channel.SendAsync(new ChatMessage(MessageType.Leave, UserName));
        }
        catch
        {
            // Bağlantı zaten kopmuş olabilir; yine de kapatmaya devam edilir.
        }

        _cts?.Cancel();
        channel.Dispose();
    }

    private async Task ReceiveLoopAsync(MessageChannel channel, CancellationToken token)
    {
        string reason = "Sunucu bağlantıyı kapattı.";
        try
        {
            while (!token.IsCancellationRequested)
            {
                ChatMessage? message = await channel.ReadAsync(token).ConfigureAwait(false);
                if (message is null)
                    break;

                if (message.Type == MessageType.UserList)
                    UserListReceived?.Invoke(message.Users ?? new List<string>());
                else
                    MessageReceived?.Invoke(message);
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or SocketException)
        {
            reason = "Sunucu ile bağlantı koptu.";
        }
        finally
        {
            channel.Dispose();
            if (ReferenceEquals(_channel, channel))
                _channel = null;

            Disconnected?.Invoke(_userRequestedDisconnect ? "Bağlantı kesildi." : reason);
        }
    }
}
