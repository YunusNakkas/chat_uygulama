using System.Net;
using System.Net.Sockets;
using ChatCommon;

namespace ChatServer;

/// <summary>
/// Sunucuya bağlanmış tek bir istemciyi ve temel bilgilerini temsil eder.
/// </summary>
public sealed class ClientConnection : IDisposable
{
    public MessageChannel Channel { get; }

    /// <summary>Bağlantının benzersiz kimliği.</summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>İstemcinin Join mesajıyla bildirdiği kullanıcı adı.</summary>
    public string UserName { get; set; } = "(bekleniyor)";

    /// <summary>İstemcinin IP adresi ve port bilgisi.</summary>
    public string RemoteEndPoint { get; }

    /// <summary>Bağlantının kurulduğu zaman.</summary>
    public DateTime ConnectedAt { get; } = DateTime.Now;

    /// <summary>Kullanıcı adı ile katılım tamamlandı mı?</summary>
    public bool IsJoined { get; set; }

    /// <summary>Bu istemciden gelen mesaj sayısı.</summary>
    public int MessageCount { get; set; }

    public ClientConnection(TcpClient client)
    {
        RemoteEndPoint = (client.Client.RemoteEndPoint as IPEndPoint)?.ToString() ?? "bilinmiyor";
        Channel = new MessageChannel(client);
    }

    public Task SendAsync(ChatMessage message) => Channel.SendAsync(message);

    public void Dispose() => Channel.Dispose();

    public override string ToString() => $"{UserName} ({RemoteEndPoint})";
}
