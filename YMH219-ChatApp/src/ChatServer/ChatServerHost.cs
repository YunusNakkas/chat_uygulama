using System.Net;
using System.Net.Sockets;
using ChatCommon;

namespace ChatServer;

/// <summary>
/// TcpListener ile gelen bağlantıları kabul eden, istemciler arasında
/// mesajları dağıtan sunucu sınıfı. Arayüzden bağımsızdır; olaylar (event)
/// aracılığıyla formu bilgilendirir.
/// </summary>
public sealed class ChatServerHost
{
    public const string ServerName = "Sunucu";

    private readonly List<ClientConnection> _clients = new();
    private readonly object _sync = new();
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;

    /// <summary>Sunucuda bir olay olduğunda (log satırı) tetiklenir.</summary>
    public event Action<string>? Log;

    /// <summary>Bir mesaj odaya/özel olarak iletildiğinde tetiklenir.</summary>
    public event Action<ChatMessage>? MessageRelayed;

    /// <summary>Bağlı istemci listesi değiştiğinde tetiklenir.</summary>
    public event Action? ClientsChanged;

    public bool IsRunning { get; private set; }
    public int Port { get; private set; }

    /// <summary>Bağlı istemcilerin anlık bir kopyası.</summary>
    public IReadOnlyList<ClientConnection> Clients
    {
        get { lock (_sync) return _clients.ToList(); }
    }

    /// <summary>Sunucuyu belirtilen portta başlatır ve bağlantı kabul döngüsünü çalıştırır.</summary>
    public void Start(int port)
    {
        if (IsRunning)
            throw new InvalidOperationException("Sunucu zaten çalışıyor.");

        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start(); // Port kullanımdaysa SocketException fırlatır; form yakalar.
        _cts = new CancellationTokenSource();
        Port = port;
        IsRunning = true;

        OnLog($"Sunucu {port} portunda başlatıldı.");
        _ = AcceptLoopAsync(_cts.Token);
    }

    /// <summary>Sunucuyu durdurur ve tüm istemci bağlantılarını kapatır.</summary>
    public void Stop()
    {
        if (!IsRunning) return;
        IsRunning = false;

        _cts?.Cancel();
        try { _listener?.Stop(); } catch { /* yoksay */ }

        List<ClientConnection> snapshot;
        lock (_sync)
        {
            snapshot = _clients.ToList();
            _clients.Clear();
        }

        foreach (ClientConnection c in snapshot)
            c.Dispose();

        OnLog("Sunucu durduruldu.");
        ClientsChanged?.Invoke();
    }

    private async Task AcceptLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            TcpClient tcp;
            try
            {
                tcp = await _listener!.AcceptTcpClientAsync(token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException ex)
            {
                if (token.IsCancellationRequested) break;
                OnLog($"Bağlantı kabul hatası: {ex.Message}");
                continue;
            }

            var connection = new ClientConnection(tcp);
            lock (_sync) _clients.Add(connection);
            OnLog($"Yeni bağlantı: {connection.RemoteEndPoint}");
            ClientsChanged?.Invoke();

            _ = HandleClientAsync(connection, token);
        }
    }

    /// <summary>Tek bir istemciden gelen mesajları okuyup işler.</summary>
    private async Task HandleClientAsync(ClientConnection client, CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                ChatMessage? message = await client.Channel.ReadAsync(token).ConfigureAwait(false);
                if (message is null)
                    break; // istemci bağlantıyı kapattı

                bool keepOpen = await ProcessMessageAsync(client, message).ConfigureAwait(false);
                if (!keepOpen)
                    break;
            }
        }
        catch (OperationCanceledException) { /* sunucu durduruldu */ }
        catch (IOException) { /* bağlantı beklenmedik şekilde koptu */ }
        catch (ObjectDisposedException) { /* bağlantı kapatıldı */ }
        catch (Exception ex)
        {
            OnLog($"{client} için beklenmeyen hata: {ex.Message}");
        }
        finally
        {
            await RemoveClientAsync(client).ConfigureAwait(false);
        }
    }

    /// <summary>Gelen mesajı türüne göre işler. Bağlantı kapanmalıysa false döner.</summary>
    private async Task<bool> ProcessMessageAsync(ClientConnection client, ChatMessage message)
    {
        if (!client.IsJoined)
        {
            if (message.Type != MessageType.Join)
                return true; // katılım öncesi diğer mesajlar yok sayılır

            return await HandleJoinAsync(client, message).ConfigureAwait(false);
        }

        switch (message.Type)
        {
            case MessageType.Chat:
                if (string.IsNullOrWhiteSpace(message.Text)) return true;
                client.MessageCount++;
                var chat = new ChatMessage(MessageType.Chat, client.UserName, message.Text.Trim());
                await BroadcastAsync(chat).ConfigureAwait(false);
                MessageRelayed?.Invoke(chat);
                ClientsChanged?.Invoke();
                return true;

            case MessageType.Private:
                if (string.IsNullOrWhiteSpace(message.Text)) return true;
                await HandlePrivateAsync(client, message).ConfigureAwait(false);
                return true;

            case MessageType.Leave:
                return false;

            default:
                return true;
        }
    }

    private async Task<bool> HandleJoinAsync(ClientConnection client, ChatMessage message)
    {
        string name = (message.Sender ?? string.Empty).Trim();

        string? error = ValidateUserName(name);
        if (error is not null)
        {
            await TrySendAsync(client, new ChatMessage(MessageType.JoinRejected, ServerName, error)).ConfigureAwait(false);
            OnLog($"{client.RemoteEndPoint} katılım reddedildi: {error}");
            return false;
        }

        client.UserName = name;
        client.IsJoined = true;

        await TrySendAsync(client, new ChatMessage(MessageType.JoinAccepted, ServerName,
            $"Sohbete hoş geldin, {name}!")).ConfigureAwait(false);

        OnLog($"{name} ({client.RemoteEndPoint}) sohbete katıldı.");
        ClientsChanged?.Invoke();

        var info = new ChatMessage(MessageType.System, ServerName, $"{name} sohbete katıldı.");
        await BroadcastAsync(info).ConfigureAwait(false);
        MessageRelayed?.Invoke(info);
        await BroadcastUserListAsync().ConfigureAwait(false);
        return true;
    }

    private string? ValidateUserName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Kullanıcı adı boş olamaz.";
        if (name.Length > 20)
            return "Kullanıcı adı en fazla 20 karakter olabilir.";
        if (name.Equals(ServerName, StringComparison.OrdinalIgnoreCase))
            return "Bu kullanıcı adı ayrılmıştır.";

        lock (_sync)
        {
            if (_clients.Any(c => c.IsJoined && c.UserName.Equals(name, StringComparison.OrdinalIgnoreCase)))
                return $"\"{name}\" kullanıcı adı zaten kullanımda.";
        }
        return null;
    }

    private async Task HandlePrivateAsync(ClientConnection sender, ChatMessage message)
    {
        ClientConnection? target;
        lock (_sync)
        {
            target = _clients.FirstOrDefault(c => c.IsJoined &&
                c.UserName.Equals(message.Recipient, StringComparison.OrdinalIgnoreCase));
        }

        if (target is null)
        {
            await TrySendAsync(sender, new ChatMessage(MessageType.Error, ServerName,
                $"\"{message.Recipient}\" adlı kullanıcı bulunamadı.")).ConfigureAwait(false);
            return;
        }

        sender.MessageCount++;
        var pm = new ChatMessage(MessageType.Private, sender.UserName, message.Text!.Trim(), target.UserName);
        await TrySendAsync(target, pm).ConfigureAwait(false);
        if (target != sender)
            await TrySendAsync(sender, pm).ConfigureAwait(false); // gönderene de onay olarak gider
        MessageRelayed?.Invoke(pm);
        ClientsChanged?.Invoke();
    }

    /// <summary>Sunucu yöneticisinin arayüzden tüm istemcilere duyuru göndermesi.</summary>
    public async Task SendAnnouncementAsync(string text)
    {
        var msg = new ChatMessage(MessageType.Chat, ServerName, text);
        await BroadcastAsync(msg).ConfigureAwait(false);
        MessageRelayed?.Invoke(msg);
    }

    /// <summary>Seçili istemcinin bağlantısını sunucu tarafından keser.</summary>
    public async Task KickAsync(Guid clientId)
    {
        ClientConnection? client;
        lock (_sync) client = _clients.FirstOrDefault(c => c.Id == clientId);
        if (client is null) return;

        await TrySendAsync(client, new ChatMessage(MessageType.System, ServerName,
            "Bağlantınız sunucu tarafından kesildi.")).ConfigureAwait(false);
        client.Dispose(); // okuma döngüsü sonlanır, RemoveClientAsync çağrılır
    }

    private async Task BroadcastAsync(ChatMessage message)
    {
        List<ClientConnection> targets;
        lock (_sync) targets = _clients.Where(c => c.IsJoined).ToList();

        await Task.WhenAll(targets.Select(c => TrySendAsync(c, message))).ConfigureAwait(false);
    }

    private async Task BroadcastUserListAsync()
    {
        List<string> users;
        lock (_sync) users = _clients.Where(c => c.IsJoined).Select(c => c.UserName).OrderBy(n => n).ToList();

        await BroadcastAsync(new ChatMessage(MessageType.UserList, ServerName) { Users = users }).ConfigureAwait(false);
    }

    /// <summary>Gönderim hatasında uygulamayı çökertmek yerine hatayı loglar.</summary>
    private async Task TrySendAsync(ClientConnection client, ChatMessage message)
    {
        try
        {
            await client.SendAsync(message).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or SocketException or InvalidOperationException)
        {
            OnLog($"{client} adresine gönderilemedi: {ex.Message}");
        }
    }

    private async Task RemoveClientAsync(ClientConnection client)
    {
        bool removed;
        lock (_sync) removed = _clients.Remove(client);
        client.Dispose();

        if (!removed) return; // Stop() tarafından zaten temizlendi

        OnLog($"{client} bağlantısı kapandı.");
        ClientsChanged?.Invoke();

        if (client.IsJoined && IsRunning)
        {
            var info = new ChatMessage(MessageType.System, ServerName, $"{client.UserName} sohbetten ayrıldı.");
            await BroadcastAsync(info).ConfigureAwait(false);
            MessageRelayed?.Invoke(info);
            await BroadcastUserListAsync().ConfigureAwait(false);
        }
    }

    private void OnLog(string text) => Log?.Invoke($"[{DateTime.Now:HH:mm:ss}] {text}");
}
