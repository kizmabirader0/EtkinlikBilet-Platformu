# EtkinlikBilet: Etkinlik Bileti Satış Platformu

EtkinlikBilet, oturmalı ve ayakta bölümleri olan etkinlikler için geliştirilen bir bilet satış sistemidir. Yönetici salon planını oluşturur, her etkinlik için bölüm fiyatlarını ve kontenjanları belirler. Ziyaretçiler yayımlanan etkinlikleri, fiyatları ve koltuk planlarını API üzerinden görebilir.

## Geliştirme durumu

| Aşama | Tamamlanan çalışmalar |
| --- | --- |
| 1. hafta | Proje iskeleti, veritabanı modeli, kullanıcı kaydı, oturum ve roller |
| 2. hafta | Salon ve koltuk düzeni, etkinlik yönetimi, bölüm fiyatları, kontenjanlar ve etkinlik kataloğu |

Bu sürümde satışa açılan etkinlik katalogda görünür. Henüz bilet satın alınamaz. Sıradaki aşamada beş dakikalık rezervasyon, süre dolunca yerlerin serbest kalması ve eşzamanlı isteklerde çift satışın önlenmesi ele alınacak. Angular arayüzü, koltuk önerisi, katılımcı atama, indirim ve ödeme simülasyonu daha sonraki aşamalarda geliştirilecek.

## Windows'ta kurulum ve güncelleme

.NET 10 SDK, SQL Server Express LocalDB ve PowerShell gerekir. Komutları `EtkinlikBilet.slnx` dosyasının bulunduğu klasörde çalıştırın.

### İlk haftadan güncelleme

Çalışan API'yi `Ctrl+C` ile durdurun. Yerel değişiklikleriniz varsa önce yedekleyin.

- **Git ile klonladıysanız** mevcut klasörde `main` dalındayken `git pull --ff-only origin main` çalıştırın. Tekrar klonlamanız gerekmez.
- **ZIP indirdiyseniz** GitHub'dan güncel ZIP'i indirip yeni bir klasöre çıkarın. Eski dosyaların kalmaması için önceki klasörün üzerine açmayın.

### Projeyi ve veritabanını hazırlama

Hem ilk kurulumda hem de güncellemede aşağıdaki komutları çalıştırın.

```powershell
dotnet tool restore
dotnet restore
dotnet build
dotnet ef database update --project .\src\EtkinlikBilet.Api
```

Son komut `(localdb)\MSSQLLocalDB` üzerindeki `EtkinlikBiletDb` veritabanına eksik migration'ları uygular. Aynı veritabanını kullanıyorsanız mevcut hesaplarınız korunur. Yönetici hesabınız varsa [API'yi başlatma](#apiyi-başlatma) adımına geçin.

Güncelleme, ilk haftadan kalan etkinlikleri taslak olarak işaretler ve bitiş saati olmayanlara bir saatlik süre atar. Bu süreleri ve varsa saat çakışmalarını kontrol edin. Yeni etkinliklerde başlangıç ve bitiş zorunludur.

### Yönetici hesabı oluşturma

Yönetici hesabınız varsa bu adımı atlayın. Yeni hesap için en az 8 karakterli, büyük ve küçük harf, rakam ve özel karakter içeren bir parola belirleyin. Komut mevcut hesabın parolasını değiştirmez.

```powershell
$env:ETKINLIKBILET_ADMIN_ADI = "yonetici"
$sifre = Read-Host "Yönetici parolası" -AsSecureString
try {
    $env:ETKINLIKBILET_ADMIN_PAROLA = [System.Net.NetworkCredential]::new('', $sifre).Password
    dotnet run --no-build --project .\src\EtkinlikBilet.Api -- --yonetici-olustur
} finally {
    Remove-Item Env:\ETKINLIKBILET_ADMIN_PAROLA -ErrorAction SilentlyContinue
    Remove-Item Env:\ETKINLIKBILET_ADMIN_ADI -ErrorAction SilentlyContinue
    $sifre.Dispose()
}
```

### API'yi başlatma

```powershell
dotnet dev-certs https --trust
dotnet run --no-build --project .\src\EtkinlikBilet.Api --launch-profile https
```

İlk komut geliştirme sertifikası için Windows onayı isteyebilir. Terminali açık bırakın. Tarayıcıda [API durumunu](https://localhost:7073/api/durum) ve [etkinlik listesini](https://localhost:7073/api/etkinlikler) kontrol edin. Ana sayfa henüz yoktur. Satışa açık ve ileri tarihli etkinlik yoksa liste `[]` döner.

## Testler

İlk betik oturum, CSRF ve yetkiler için 13 kontrol yapar. İkinci betik 76 kontrolle hesap kilidini, Türkçe kullanıcı adlarını, koltuk kimliklerini, zaman çakışmalarını, fiyatlandırmayı, katalog görünürlüğünü ve silme kurallarını sınar.

API çalışırken proje klasöründe ikinci bir PowerShell terminali açın. Aşağıdaki komutlarda kendi yönetici adınızı kullanın. Her betik yönetici parolasını ayrı ayrı sorar. Betikleri aynı dakika içinde tekrarlarsanız istek sınırı nedeniyle beklenmedik bir `429` alabilirsiniz. Tekrar denemeden önce bir dakika bekleyin.

```powershell
.\scripts\Hafta1-Kontrol.ps1 -YoneticiAdi "yonetici"
.\scripts\Hafta2-Kontrol.ps1 -YoneticiAdi "yonetici"
```

**Bu iki betik çalışan API'nin bağlı olduğu veritabanına kayıt ekler.** Deneme kullanıcıları, salonlar ve etkinlikler otomatik silinmez. Test için ayrı bir geliştirme veritabanı kullanın. `OK` beklenen yanıtın alındığını gösterir. Örneğin normal kullanıcının yönetim alanına erişemediğini doğrulayan `OK 403` başarılı bir kontroldür.

Hız sınırını ayrıca denemek için yerel API'yi yeniden başlatıp başka istek göndermeden aşağıdaki betiği çalıştırın. Sonraki oturum testleri için API'yi yeniden başlatın veya bir dakika bekleyin.

```powershell
.\scripts\HizSiniri-Kontrol.ps1
```

## Hesap ve yetki

API aynı IP adresinden bir dakikalık sabit pencerede en fazla 15 giriş ve 10 kayıt isteği kabul eder. Kotalar bağımsızdır. Sınır aşıldığında HTTP 429 döner. Bu sınır, hesap kilidinden ayrıdır ve uygulama yeniden başlatıldığında sıfırlanır. Aynı ağı paylaşanlar ortak kotayı kullanabilir.

- `POST /api/hesap/kayit` yeni hesaba `Kullanici` rolü verir. Kullanıcı adlarında Türkçe harfler desteklenir. Aramada i, İ, ı ve I eşdeğer kabul edilir.
- `POST /api/hesap/giris` başarılı olduğunda oturum çerezi gönderilir. Art arda beş yanlış denemede hesap beş dakika kilitlenir. API `429` yanıtında `hata`, `kalanSaniye`, `kilitBitisi` ve `Retry-After` başlığını döndürür.
- `GET /api/hesap/ben` oturum bilgilerini gösterir. `POST /api/hesap/cikis` oturumu kapatır.

POST, PUT ve DELETE isteklerinden önce aynı oturumda `GET /api/hesap/csrf` çağrısı yapın. Yanıttaki `token` değerini `X-CSRF-TOKEN` başlığında gönderin. Giriş ve çıkıştan sonra yeni belirteç alın.

## Yönetici örneği

Tablodaki yolların başına `/api/yonetim` ekleyin. Örneklerde salon ve etkinlik kimliği 1, oturmalı bölüm kimliği 1, ayakta bölüm kimliği 2 olarak varsayılmıştır. Kendi yanıtlarınızdaki kimlikleri kullanın.

| İşlem | Yöntem ve yol | Örnek JSON |
| --- | --- | --- |
| Salon oluştur | `POST /salonlar` | `{"ad":"Salon 8"}` |
| Üç sıra oluştur | `POST /salonlar/1/bolumler` | `{"ad":"Tribün","tur":"Oturmali","siralar":[10,12,10]}` |
| Ayakta bölüm ekle | `POST /salonlar/1/bolumler` | `{"ad":"Saha","tur":"Ayakta","kapasite":500}` |
| Planı incele | `GET /salonlar/1` | — |
| Taslak etkinlik oluştur | `POST /etkinlikler` | `{"ad":"Konser","salonId":1,"baslangic":"2030-06-20T20:00:00+03:00","bitis":"2030-06-20T22:00:00+03:00"}` |
| 32 koltuğu fiyatlandır | `PUT /etkinlikler/1/bolumler/1` | `{"satisKapasitesi":32,"tabanFiyat":750}` |
| Ayakta kontenjan belirle | `PUT /etkinlikler/1/bolumler/2` | `{"satisKapasitesi":400,"tabanFiyat":500}` |
| Katalogda yayımla | `PUT /etkinlikler/1/durum` | `{"durum":"Acik"}` |

**Kısmi kontenjan örneği.** Etkinliği yayımlamadan önce 32 koltuğun tamamı yerine yalnızca ilk sıradaki 1 ve 3 numaralı koltukları açabilirsiniz. Salon planında `sira` ve `numara` alanlarından bu koltukları bulun. `id` değerleri 41 ve 43 ise oturmalı bölümün fiyat isteğini aşağıdaki gövdeyle gönderin.

```json
{"satisKapasitesi":2,"tabanFiyat":750,"koltukIdleri":[41,43]}
```

Ayakta bölümde yalnızca adet ve fiyat belirtilir. Oturmalı bölümde en fazla 50.000 koltuk oluşturulur. Aynı fiziksel salon farklı etkinliklerde farklı fiyat ve kontenjanlarla kullanılabilir.

Salonları ve etkinlikleri `GET /salonlar` ve `GET /etkinlikler` ile listeleyin. Detay için yolun sonuna `/{id}` ekleyin. Düzenlemek için ilgili kaydın adresine oluşturma gövdesini PUT ile gönderin.

Taslak etkinliği ve fiyatlarını doğrudan düzenleyebilirsiniz. Satış açıksa önce durumu `Kapali` yapın. `Kapali` veya `Acik` durumundaki etkinlik taslağa dönemez. Rezervasyon geçmişi olan etkinlikler düzenlenemez. Etkinliğin salonu sabittir. Etkinliğe bağlı fiziksel bölümün yalnızca adı değişebilir. Bir bölümü etkinlikten çıkarmak için fiyat adresine DELETE gönderin.

### Saat ve silme kuralları

Bitiş başlangıçtan sonra olmalıdır. Aynı salonda taslak ve kapalı etkinlikler dahil çakışan aralıklar HTTP 409 ile reddedilir. Bir etkinliğin bittiği anda diğeri başlayabilir. Satışı kapatmak salonu boşaltmaz.

Yönetici aşağıdaki işlemleri `/api/yonetim` altında yapabilir. Başarılı silme 204, bulunamayan kayıt 404, kullanımda olan kayıt 409 döndürür.

| DELETE yolu | Koşul ve sonuç |
| --- | --- |
| `/salonlar/{id}` | Hiçbir etkinliğe bağlı olmayan salon, bölümleri ve koltuklarıyla silinir. |
| `/salonlar/{salonId}/bolumler/{id}` | Etkinliğe bağlı olmayan bölüm ve koltukları silinir. Yalnızca adı değiştirilen bölümde koltuk kimlikleri korunur. |
| `/etkinlikler/{id}` | Yalnızca satış ve rezervasyon geçmişi olmayan taslak, etkinliğe ait fiyat ve koltuk kayıtlarıyla silinir. Fiziksel salon planı korunur. |

## Herkese açık katalog

- `GET /api/etkinlikler` satışa açık, ileri tarihli etkinlikleri listeler.
- `GET /api/etkinlikler/{id}` bölümleri, fiyatları ve satış kontenjanlarını gösterir.
- `GET /api/etkinlikler/{id}/bolumler/{bolumId}/koltuklar` oturmalı bölümde etkinliğe ayrılan koltukları döndürür. Etkinlik detayındaki `bolumId` kullanılır. Ayakta bölümde bu istek `400` döndürür.

## Kodun yapısı

ASP.NET Core Web API, iş kuralları ve veri erişimi tek uygulamada çalışır. ASP.NET Core Identity hesapları ve oturumları yönetir. Yönetim isteklerini `Controllers/Yonetim` karşılar. Salon, bölüm ve etkinlik kuralları `Managers/Yonetim` içindedir. `Repositories` sınıfları EF Core üzerinden SQL Server ile iletişim kurar. `DTOs` istek ve yanıt biçimlerini, `Models` veritabanı kayıtlarını tanımlar.
