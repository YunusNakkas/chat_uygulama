namespace ChatCommon;

/// <summary>
/// İstemci ile sunucu arasında taşınan mesajların türleri.
/// </summary>
public enum MessageType
{
    /// <summary>İstemci → Sunucu: kullanıcı adıyla katılma isteği.</summary>
    Join,
    /// <summary>Sunucu → İstemci: katılma isteği kabul edildi.</summary>
    JoinAccepted,
    /// <summary>Sunucu → İstemci: katılma isteği reddedildi (ör. kullanıcı adı kullanımda).</summary>
    JoinRejected,
    /// <summary>Odaya (herkese) gönderilen sohbet mesajı.</summary>
    Chat,
    /// <summary>Tek bir kullanıcıya gönderilen özel mesaj.</summary>
    Private,
    /// <summary>Sunucunun ürettiği bilgilendirme mesajı (katıldı/ayrıldı vb.).</summary>
    System,
    /// <summary>Sunucu → İstemci: çevrimiçi kullanıcı listesi.</summary>
    UserList,
    /// <summary>İstemci → Sunucu: bağlantıyı düzgün şekilde kapatma bildirimi.</summary>
    Leave,
    /// <summary>Hata bildirimi (ör. özel mesaj alıcısı bulunamadı).</summary>
    Error
}
