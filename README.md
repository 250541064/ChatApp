# YMH219 - İstemci-Sunucu Chat Uygulaması

TCP/IP üzerinden çalışan, bir sunucu ve birden fazla istemciden oluşan Windows Forms sohbet uygulaması. `TcpListener` / `TcpClient`, `async/await` ve satır tabanlı JSON mesaj protokolü kullanılmıştır.

## Kullanılan Teknolojiler

- C# / .NET 8 (`net8.0-windows`, ortak kütüphane `net8.0`)
- Windows Forms
- `System.Net.Sockets` (`TcpListener`, `TcpClient`, `NetworkStream`)
- `StreamReader` / `StreamWriter` (satır tabanlı okuma/yazma)
- `System.Text.Json` (mesajların JSON'a dönüştürülmesi)
- Harici NuGet paketi yoktur

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/<kullanici-adi>/YMH219-ChatApp.git`
2. `YMH219-ChatApp.sln` dosyasını Visual Studio 2022 ile açın.
3. Solution'a sağ tıklayın → **Configure Startup Projects** → **Multiple startup projects** → `ChatServer` ve `ChatClient` için **Start** seçin.
4. `F5` ile çalıştırın.
5. Sunucu penceresinde **Sunucuyu Başlat**'a basın (varsayılan port: 5000).
6. İstemcide kullanıcı adı yazıp **Bağlan**'a basın.
7. Birden fazla istemci denemek için `ChatClient\bin\Debug\net8.0-windows\ChatClient.exe` dosyasını ikinci kez açın.

> Yerel ağda başka bir bilgisayardan bağlanmak için istemcide sunucu bilgisayarın IP adresini yazın. Windows Güvenlik Duvarı ilk çalıştırmada izin isteyebilir.

## Temel Özellikler

**Sunucu**
- Belirlenen portta `TcpListener` ile bağlantıları kabul eder; her istemci ayrı bir asenkron görevde işlenir.
- Bağlı istemcileri **kullanıcı adı, IP:Port ve bağlanma saati** ile `ListView` üzerinde listeler.
- Tüm olayları zaman bilgisiyle günlüğe yazar.
- Tüm istemcilere sunucu duyurusu gönderebilir.
- Aynı kullanıcı adıyla ikinci girişi reddeder.

**İstemci**
- Sunucu adresi, port ve **kullanıcı adı** ile bağlanır.
- **Bağlan**, **Mesaj Gönder** ve **Bağlantıyı Kes** işlevleri.
- Gönderilen ve alınan mesajlar `[SS:dd:ss]` zaman bilgisiyle gösterilir.
- Çevrimiçi kullanıcı listesi anlık güncellenir.
- Bağlantı hataları (sunucu kapalı, zaman aşımı, bağlantı kopması) uygulamayı kapatmadan kullanıcıya bildirilir.

### İsteğe Bağlı Geliştirmeler (yapıldı)

- **Birden fazla istemci aynı odada** (genel sohbet) mesajlaşabilir.
- **Özel mesaj**: sağdaki listeden kullanıcı seçip "Seçili kişiye özel mesaj" kutusunu işaretleyin.
- **Mesaj geçmişi dosyaya kaydedilir**: sunucu otomatik olarak `history\chat_yyyyMMdd.txt` dosyasına yazar; istemcide **Geçmişi Kaydet** butonu vardır.

## Mesaj Protokolü

Her mesaj tek satırlık bir JSON nesnesidir:

```json
{"Type":"Chat","From":"ali","To":null,"Text":"Merhaba","Timestamp":"2026-11-29T14:00:00","Users":null}
```

Türler: `Join`, `JoinAccepted`, `JoinRejected`, `Chat`, `Private`, `System`, `UserList`, `Leave`.

## Proje Yapısı ve Sınıf Tasarımı

```
YMH219-ChatApp/
├── ChatCommon/                 (sınıf kütüphanesi - iki uygulamanın ortak kodu)
│   ├── ChatMessage.cs          Mesaj modeli + MessageType enum'u
│   ├── MessageSerializer.cs    JSON dönüşümü
│   ├── MessageConnection.cs    TcpClient üzerinde satır tabanlı gönder/al (thread-safe yazma)
│   └── ChatHistoryLogger.cs    Geçmişi dosyaya yazma
├── ChatServer/
│   ├── ChatServerCore.cs       Dinleme, kabul, yayın (broadcast), özel mesaj, kullanıcı listesi
│   ├── ClientSession.cs        Bağlı tek bir istemcinin bilgileri
│   └── MainForm.cs             Sunucu arayüzü
└── ChatClient/
    ├── ChatClientCore.cs       Bağlanma, giriş, mesaj alma döngüsü, bağlantı kesme
    └── MainForm.cs             İstemci arayüzü
```

- Ağ kodu (`ChatServerCore`, `ChatClientCore`) formlardan ayrıdır; formlar yalnızca olaylara (`event`) abone olur.
- Arayüz kontrolleri `InvokeRequired` / `BeginInvoke` ile yalnızca UI iş parçacığında güncellenir.
- Gönderen adı sunucuda zorla atanır; istemci başka biri adına mesaj gönderemez.

## Ekran Görüntüleri

| Sunucu | İstemciler |
|---|---|
| ![Sunucu](docs/screenshots/sunucu.png) | ![İstemci](docs/screenshots/istemci.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- Mesajlar şifrelenmez; yalnızca ders ve yerel ağ kullanımı içindir.
- Tek bir genel oda vardır; birden fazla oda desteği eklenebilir.
- Sunucu kapanınca istemciler "bağlantı koptu" bilgisi alır, otomatik yeniden bağlanma yoktur.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Eren Alptekin
- **Öğrenci No:** 250541064
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
