# YMH219 - Key Event Logger (Eğitsel)

Windows Forms'ta klavye olaylarının (`KeyDown`, `KeyUp`) nasıl yakalandığını ve işlendiğini gösteren eğitsel bir uygulama. Uygulama penceresi aktifken basılan tuşlar, zaman bilgisiyle birlikte listelenir; kayıtlar istenirse yerel bir `.txt` dosyasına kaydedilebilir.

Bu proje **Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında hazırlanmıştır.

> **Kapsam ve güvenlik sınırı:** Bu uygulama gerçek bir sistem keylogger'ı **değildir**. Tuşlar yalnızca formun kendi `KeyDown`/`KeyUp` olaylarıyla, **yalnızca uygulamanın penceresi aktifken** yakalanır. Global klavye kancası (global hook) kullanılmaz; uygulama arka planda veya gizli çalışmaz, başlangıçta otomatik açılmaz, başka uygulamalardan veri toplamaz ve kayıtları ağ üzerinden hiçbir yere göndermez.

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET 10 (Windows Forms)
- **Geliştirme ortamı:** Visual Studio Community 2026
- **Klavye olayları:** `KeyDown`, `KeyUp` ve `KeyPreview`
- **Dosya işlemleri:** `System.IO` (`StreamWriter`, `SaveFileDialog`)
- **İstatistik:** LINQ (`GroupBy`, `OrderByDescending`)
- **NuGet paketleri:** Ek bir NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows, Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü ile) ya da .NET 10 SDK.

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/cansudesayin/YMH219-KeyEventLogger.git
   ```
2. `YMH219-KeyEventLogger.slnx` dosyasını Visual Studio ile açın.
3. **F5** (ya da **Ctrl+F5**) ile çalıştırın.

Komut satırından:

```bash
cd YMH219-KeyEventLogger
dotnet run --project KeyEventLogger
```

## Temel Özellikler

- **Tuş olaylarını listeleme:** Pencere aktifken basılan her tuş; saat (milisaniye dahil), olay türü ve tuş adıyla listede gösterilir.
- **Kombinasyonlar ve okunabilir adlar:** `Ctrl + C`, `Shift + 1` gibi kombinasyonlar tanınır; `Capital`, `Back`, `ControlKey` gibi teknik adlar `CapsLock`, `Backspace`, `Ctrl` olarak gösterilir.
- **Başlat / Durdur:** Kayıt yalnızca **Başlat**'a basıldıktan sonra yapılır; **Durdur** ile kayıt kesilir.
- **Kayıt durumu göstergesi:** Yeşil **● KAYIT AÇIK** / gri **○ KAYIT KAPALI** etiketi, pencere başlığı ve butonların etkin/pasif durumu kaydın açık olup olmadığını gösterir.
- **KeyUp seçeneği:** İstenirse tuş bırakma (`KeyUp`) olayları da kaydedilir.
- **Temizle:** Ekrandaki kayıtlar ve istatistikler silinir.
- **TXT olarak kaydetme:** Kayıtlar, toplam sayı ve istatistiklerle birlikte kullanıcının seçtiği konuma `.txt` dosyası olarak yazılır. Dosya yazılamazsa kullanıcıya hata mesajı gösterilir.
- **İstatistikler:** Toplam tuş basımı ve en sık kullanılan 5 tuş anlık olarak gösterilir.

## Sınıf Tasarımı

| Sınıf | Görevi |
|---|---|
| `TusKaydi` | Tek bir klavye olayı: zaman, olay türü (`OlayTuru` enum), tuş, değiştirici tuşlar ve okunabilir tuş adı |
| `KayitDefteri` | Kayıt listesi, kaydın açık/kapalı durumu, istatistikler ve TXT'ye yazma |
| `Form1` | Arayüz, klavye olaylarını yakalama, butonlar ve durum göstergesi |

## Ekran Görüntüleri

**Kayıt açıkken: tuş listesi ve istatistikler**

![Kayıt açık](ekran-goruntuleri/ekran1.png)

**Kayıt durdurulduktan sonra**

![Kayıt kapalı](ekran-goruntuleri/ekran2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Tuşlar yalnızca uygulama penceresi aktifken yakalanır (bu bilinçli bir güvenlik sınırıdır).
- Odak bir butondayken **Boşluk** veya **Enter** tuşu o butonu da tetikleyebilir; yazmak için deneme alanının kullanılması önerilir.
- Tuş adları klavye düzeninden bağımsız olarak `Keys` sabitlerine göre gösterilir; Türkçe klavyedeki bazı özel karakterler (`Oem...`) teknik adlarıyla görünebilir.
- Kayıtlar yalnızca kullanıcı **TXT Olarak Kaydet**'e bastığında dosyaya yazılır; uygulama kapatılınca ekrandaki kayıtlar silinir.
- İleride eklenebilecekler: tarih/saat aralığına göre filtreleme, olay türüne göre filtreleme.

## Öğrenci Bilgileri

- **Ad Soyad:** Cansude Sayın
- **Öğrenci No:** 250541096
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
