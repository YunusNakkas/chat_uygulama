# YMH219-ChatApp — İstemci-Sunucu Chat Uygulaması

**Ders:** Nesne Tabanlı Programlama (YMH 219) — 5. Ödev  
**Öğrenci:** Yunus Emre Nakkaş — Öğrenci No: 250542021

TCP/IP üzerinden haberleşen, **Windows Forms** ile geliştirilmiş bir istemci-sunucu sohbet uygulamasıdır.
Bir sunucu uygulaması bağlantıları kabul eder; birden fazla istemci kullanıcı adıyla bağlanıp aynı sohbet
odasında mesajlaşabilir, birbirlerine özel mesaj gönderebilir ve mesaj geçmişini dosyaya kaydedebilir.

---

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve çatısı |
| Windows Forms | Sunucu ve istemci arayüzleri |
| `TcpListener` / `TcpClient` | TCP/IP bağlantısı (System.Net.Sockets) |
| `NetworkStream` + `StreamReader` / `StreamWriter` | Satır tabanlı mesaj okuma/yazma |
| `async` / `await`, `CancellationToken`, `SemaphoreSlim` | Asenkron ağ işlemleri, güvenli eşzamanlı yazma |
| `System.Text.Json` | Mesajların JSON olarak serileştirilmesi |
| Visual Studio 2026 | Geliştirme ortamı |

> Harici NuGet paketi **kullanılmamıştır**; yalnızca .NET'in yerleşik kütüphaneleri kullanılmıştır.

---

## Proje Yapısı

```
YMH219-ChatApp/
├── YMH219-ChatApp.slnx          # Visual Studio çözüm dosyası
├── .gitignore                   # bin/, obj/, .vs/ vb. hariç tutulur
├── README.md
├── docs/screenshots/            # README ekran görüntüleri
└── src/
    ├── ChatCommon/              # Ortak sınıf kütüphanesi (protokol)
    │   ├── MessageType.cs       # Mesaj türleri (enum)
    │   ├── ChatMessage.cs       # Mesaj modeli + JSON dönüşümü
    │   └── MessageChannel.cs    # TcpClient üzerinde satır tabanlı okuma/yazma
    ├── ChatServer/              # Sunucu (WinForms)
    │   ├── ChatServerHost.cs    # TcpListener, bağlantı kabulü, mesaj dağıtımı
    │   ├── ClientConnection.cs  # Bağlı istemci bilgisi (ad, IP:port, zaman)
    │   └── ServerForm.cs        # Sunucu arayüzü
    └── ChatClient/              # İstemci (WinForms)
        ├── ChatClientConnection.cs  # Bağlan / gönder / al / bağlantıyı kes
        └── ClientForm.cs            # İstemci arayüzü
```

### Nesne Tabanlı Tasarım

- **Katmanlara ayırma:** Ağ mantığı (`ChatServerHost`, `ChatClientConnection`) formlardan tamamen ayrıdır.
  Formlar yalnızca bu sınıfların metotlarını çağırır ve **olaylarına (event)** abone olur.
- **Ortak kütüphane:** Hem sunucu hem istemci aynı `ChatCommon` projesini kullanır; protokol tek yerde tanımlıdır.
- **Kapsülleme:** `MessageChannel` sınıfı akış (stream) ayrıntılarını gizler, dışarıya yalnızca
  `ReadAsync` / `SendAsync` sunar. Aynı anda birden fazla görevin yazmasını `SemaphoreSlim` ile sıraya koyar.
- **Arayüzün eş zamanlı güncellenmesi:** Ağ olayları arka plan iş parçacıklarından gelir; formlar
  `BeginInvoke` ile güncellemeyi UI iş parçacığına aktarır (`RunOnUi` metodu).

### Mesaj Protokolü

Her mesaj, tek satırlık bir JSON nesnesi olarak gönderilir (satır sonu `\n` ile ayrılır):

```json
{"Type":"Chat","Sender":"ahmet","Text":"Merhaba!","Timestamp":"2026-11-28T20:36:48"}
```

| Tür | Yön | Açıklama |
|---|---|---|
| `Join` | İstemci → Sunucu | Kullanıcı adıyla katılma isteği |
| `JoinAccepted` / `JoinRejected` | Sunucu → İstemci | Katılım sonucu (ör. ad zaten kullanımda) |
| `Chat` | İki yönlü | Odaya (herkese) mesaj |
| `Private` | İki yönlü | Belirli bir kullanıcıya özel mesaj |
| `System` | Sunucu → İstemci | "X katıldı / ayrıldı" bilgilendirmeleri |
| `UserList` | Sunucu → İstemci | Güncel çevrimiçi kullanıcı listesi |
| `Leave` | İstemci → Sunucu | Bağlantıyı düzgün kapatma bildirimi |
| `Error` | Sunucu → İstemci | Hata bildirimi (ör. alıcı bulunamadı) |

---

## Kurulum ve Çalıştırma

### Gereksinimler
- Windows 10/11
- Visual Studio 2022 (17.14+) veya Visual Studio 2026 — **".NET masaüstü geliştirme"** iş yükü
- .NET 10 SDK

### Visual Studio ile
1. `YMH219-ChatApp.slnx` dosyasını Visual Studio ile açın.
2. Çözüme sağ tıklayın → **Başlangıç Projelerini Yapılandır** → **Birden çok başlangıç projesi** seçin;
   `ChatServer` ve `ChatClient` için **Başlat** seçin.
3. **F5** ile çalıştırın.
4. Sunucu penceresinde portu (varsayılan `5000`) seçip **Başlat**'a basın.
5. İstemci penceresinde sunucu IP'si (`127.0.0.1`), port ve kullanıcı adını girip **Bağlan**'a basın.
6. İkinci bir istemci açmak için `src/ChatClient/bin/Debug/net10.0-windows/ChatClient.exe` dosyasını
   tekrar çalıştırın (veya Solution Explorer'da ChatClient → sağ tık → *Hata Ayıkla → Yeni Örnek Başlat*).

### Komut satırı ile
```powershell
dotnet build YMH219-ChatApp.slnx
dotnet run --project src/ChatServer
dotnet run --project src/ChatClient   # her istemci için ayrı terminalde
```

### Yerel ağda (farklı bilgisayarlar) kullanım
- Sunucu tüm ağ arayüzlerini (`IPAddress.Any`) dinler.
- İstemcide **Sunucu IP** alanına sunucu bilgisayarın yerel IP'sini (ör. `192.168.1.25`) yazın
  (`ipconfig` ile öğrenilebilir).
- İlk çalıştırmada Windows Güvenlik Duvarı izin isteyebilir; **Özel ağlar** için izin verin.

---

## Uygulamanın Temel Özellikleri

### Asgari gereksinimler
- ✅ Aynı bilgisayarda veya yerel ağda çalışan **bir sunucu ve birden fazla istemci**
- ✅ İstemcinin **kullanıcı adı** ile bağlanması (boş / 20 karakterden uzun / aynı ad reddedilir)
- ✅ Gönderilen ve alınan mesajların **zaman bilgisiyle** (`[HH:mm:ss]`) gösterilmesi
- ✅ **Bağlan**, **Mesaj Gönder** ve **Bağlantıyı Kes** işlevleri
- ✅ Bağlantı hatalarının uygulamayı kapatmadan **kullanıcıya bildirilmesi**
  (sunucu kapalı, yanlış IP/port, zaman aşımı, ad kullanımda, bağlantı koptu, port meşgul)
- ✅ Sunucuda bağlı istemcilerin **kullanıcı adı, IP:Port, bağlanma zamanı ve mesaj sayısının** listelenmesi
- ✅ Bağlantı durumu göstergesi (yeşil: bağlı / turuncu: bağlanıyor / kırmızı: bağlı değil)

### İsteğe bağlı geliştirmeler
- ✅ **Birden fazla istemcinin aynı odaya katılması** — mesajlar tüm kullanıcılara dağıtılır
- ✅ **Özel mesaj** — sağdaki listeden kullanıcı seçilerek yalnızca ona mesaj gönderilir
- ✅ **Mesaj geçmişini dosyaya kaydetme** — istemcide *Geçmişi Kaydet*, sunucuda *Günlüğü Kaydet* (.txt)
- ➕ Çevrimiçi kullanıcı listesinin anlık güncellenmesi
- ➕ Sunucudan tüm istemcilere **duyuru** gönderme
- ➕ Sunucu yöneticisinin seçili istemcinin **bağlantısını kesmesi**
- ➕ Mesaj türüne göre renklendirme (kendi mesajın mavi, özel mesaj mor, sistem mesajı gri)

---

## Ekran Görüntüleri

### Sunucu — bağlı istemciler ve mesaj trafiği
![Sunucu ekranı](docs/screenshots/sunucu.png)

### İstemci (ahmet) — genel ve özel mesajlar
![İstemci ekranı - ahmet](docs/screenshots/istemci-ahmet.png)

### İstemci (ayse)
![İstemci ekranı - ayse](docs/screenshots/istemci-ayse.png)

---

## Bilinen Sınırlamalar / Geliştirme Notları

- Mesajlar şifrelenmeden (düz metin) gönderilir; yalnızca güvenilir yerel ağda kullanılmalıdır.
- Kimlik doğrulama (parola) yoktur; kullanıcı adı yalnızca oturum boyunca benzersizdir.
- Tek bir sohbet odası vardır; çoklu oda desteği eklenebilir.
- Mesaj geçmişi kalıcı olarak saklanmaz; kullanıcı isterse .txt dosyasına kaydeder.
- Mesaj uzunluğu arayüzde 500 karakterle sınırlandırılmıştır.
- Olası geliştirmeler: TLS (`SslStream`) ile şifreleme, dosya gönderme, "yazıyor..." göstergesi,
  otomatik yeniden bağlanma.
