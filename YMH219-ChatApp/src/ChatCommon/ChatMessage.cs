using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChatCommon;

/// <summary>
/// Ağ üzerinden gönderilen tek bir mesajı temsil eder.
/// Her mesaj JSON'a dönüştürülüp tek satır olarak (satır sonu ile ayrılarak) gönderilir.
/// </summary>
public sealed class ChatMessage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Converters = { new JsonStringEnumConverter() },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public MessageType Type { get; set; }

    /// <summary>Mesajı gönderen kullanıcı adı (sunucu mesajlarında "Sunucu").</summary>
    public string? Sender { get; set; }

    /// <summary>Özel mesajlarda alıcı kullanıcı adı.</summary>
    public string? Recipient { get; set; }

    /// <summary>Mesaj metni.</summary>
    public string? Text { get; set; }

    /// <summary>UserList mesajında çevrimiçi kullanıcılar.</summary>
    public List<string>? Users { get; set; }

    /// <summary>Mesajın oluşturulduğu zaman.</summary>
    public DateTime Timestamp { get; set; } = DateTime.Now;

    public ChatMessage() { }

    public ChatMessage(MessageType type, string? sender = null, string? text = null, string? recipient = null)
    {
        Type = type;
        Sender = sender;
        Text = text;
        Recipient = recipient;
    }

    /// <summary>Mesajı tek satırlık JSON metnine dönüştürür.</summary>
    public string Serialize() => JsonSerializer.Serialize(this, JsonOptions);

    /// <summary>
    /// Tek satırlık JSON metninden mesaj üretir. Geçersiz veri gelirse null döner
    /// (uygulamanın çökmesini engellemek için istisna fırlatılmaz).
    /// </summary>
    public static ChatMessage? TryParse(string? line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return null;

        try
        {
            return JsonSerializer.Deserialize<ChatMessage>(line, JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Arayüzde gösterilecek biçimlendirilmiş metin.</summary>
    public string ToDisplayString()
    {
        string time = Timestamp.ToString("HH:mm:ss");
        return Type switch
        {
            MessageType.Chat => $"[{time}] {Sender}: {Text}",
            MessageType.Private => $"[{time}] (Özel) {Sender} → {Recipient}: {Text}",
            MessageType.System => $"[{time}] *** {Text}",
            MessageType.Error => $"[{time}] HATA: {Text}",
            _ => $"[{time}] {Text}"
        };
    }
}
