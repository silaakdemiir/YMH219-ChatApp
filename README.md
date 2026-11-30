# YMH219-ChatApp

Bu proje, Nesne Tabanlı Programlama dersi için hazırladığım istemci-sunucu sohbet uygulamasıdır. Çözümde iki Windows Forms projesi var: `ChatServer` (sunucu) ve `ChatClient` (istemci). İstemciler sunucuya bir kullanıcı adıyla bağlanır, gönderilen mesajlar sunucu üzerinden bağlı herkese iletilir.

## Kullanılan Teknolojiler
- C# ve .NET (Windows Forms)
- `TcpListener` ve `TcpClient` (TCP/IP bağlantısı)
- `StreamReader` ve `StreamWriter`
- `Thread` (sunucu tarafı), `async/await` (istemci tarafı)
- Visual Studio, Git ve GitHub

## Kurulum ve Çalıştırma
1. Repoyu klonla: `git clone https://github.com/silaakdemiir/YMH219-ChatApp.git`
2. `YMH219-ChatApp.slnx` dosyasını Visual Studio ile aç.
3. Önce `ChatServer` projesini çalıştır, port `5000` iken **Sunucuyu Başlat**'a bas.
4. Sonra `ChatClient` projesini çalıştır.
5. İstemcide IP (`127.0.0.1`), port ve kullanıcı adını girip **Bağlan**'a bas.

## Temel Özellikler
**Sunucu**
- Girilen portu dinler, her istemci için ayrı bir thread açar.
- Bağlı istemcilerin kullanıcı adlarını listeler.
- Bağlanma, mesaj ve ayrılma olaylarını zamanla birlikte kayıt listesine yazar.
- Gelen mesajı bağlı tüm istemcilere iletir.

**İstemci**
- Kullanıcı adı ile bağlanır, ilk gönderilen satır kullanıcı adıdır.
- Bağlan, Mesaj Gönder ve Bağlantıyı Kes işlevleri vardır.
- Gönderilen ve alınan mesajlar zaman bilgisiyle listelenir.
- Sunucu kapalıysa ya da bağlantı koparsa uygulama kapanmaz, kullanıcıya mesaj gösterir.

## Ekran Görüntüleri
Bağlantı ve mesajlaşma:

![Mesajlaşma](screenshots/ekran1.png)

Uygulamaların ilk açılış hâli:

![Başlangıç](screenshots/ekran2.png)

Sunucuya bağlanılamadığında verilen hata:

![Hata yönetimi](screenshots/ekran3.png)

## Bilinen Sınırlamalar ve Notlar
- Mesajlar şifrelenmez ve kaydedilmez, sadece ekranda gösterilir.
- Sunucu tarafında thread'lerin arayüze yazabilmesi için `CheckForIllegalCrossThreadCalls = false` kullandım. Bu basit bir çözüm, daha doğru yöntem `Invoke` kullanmaktır.
- Özel mesaj ve oda özelliği yok, mesajlar herkese gider.
- Antivirüs programım ilk derlemede `ChatClient.exe` dosyasını yanlışlıkla engelledi, uygulamayı `dotnet ChatClient.dll` komutuyla çalıştırarak test ettim.

## Öğrenci
Sıla Akdemir - 260541319
