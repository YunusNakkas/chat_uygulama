using System.Net.Sockets;
using System.Text;

namespace ChatCommon;

/// <summary>
/// Bir TcpClient üzerindeki NetworkStream'i StreamReader/StreamWriter ile sarmalar
/// ve satır tabanlı <see cref="ChatMessage"/> okuma/yazma işlemlerini sağlar.
/// Hem sunucu hem istemci tarafından kullanılır.
/// </summary>
public sealed class MessageChannel : IDisposable
{
    private readonly TcpClient _client;
    private readonly StreamReader _reader;
    private readonly StreamWriter _writer;
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private bool _disposed;

    public MessageChannel(TcpClient client)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
        NetworkStream stream = client.GetStream();
        var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        _reader = new StreamReader(stream, utf8);
        _writer = new StreamWriter(stream, utf8) { AutoFlush = true, NewLine = "\n" };
    }

    public bool IsConnected => !_disposed && _client.Connected;

    /// <summary>
    /// Bir sonraki mesajı asenkron olarak okur. Bağlantı kapandığında null döner.
    /// Geçersiz (bozuk) satırlar atlanır.
    /// </summary>
    public async Task<ChatMessage?> ReadAsync(CancellationToken token = default)
    {
        while (true)
        {
            string? line = await _reader.ReadLineAsync(token).ConfigureAwait(false);
            if (line is null)
                return null; // karşı taraf bağlantıyı kapattı

            ChatMessage? message = ChatMessage.TryParse(line);
            if (message is not null)
                return message;
        }
    }

    /// <summary>
    /// Mesajı asenkron olarak gönderir. Aynı anda birden fazla görevden yazma
    /// yapılabileceği için yazma işlemi kilit ile sıraya alınır.
    /// </summary>
    public async Task SendAsync(ChatMessage message, CancellationToken token = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        await _writeLock.WaitAsync(token).ConfigureAwait(false);
        try
        {
            await _writer.WriteLineAsync(message.Serialize().AsMemory(), token).ConfigureAwait(false);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        try { _reader.Dispose(); } catch { /* yoksay */ }
        try { _writer.Dispose(); } catch { /* yoksay */ }
        try { _client.Close(); } catch { /* yoksay */ }
        _writeLock.Dispose();
    }
}
