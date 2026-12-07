# EtkinlikBilet: Etkinlik Bileti Satış Platformu

EtkinlikBilet, numaralı koltuk ve ayakta bilet seçeneklerini desteklemek üzere geliştirilen bir etkinlik rezervasyon sistemidir.

## İlk hafta

**Proje iskeleti, veritabanı modeli, kullanıcı girişi ve roller.**

ASP.NET Core API projesi kuruldu ve ilk veri modeli EF Core ile SQL Server’a aktarıldı. Kullanıcı kaydı, çerez tabanlı giriş ve çıkış işlemleri eklendi. Yeni hesaplar `Kullanici` rolüyle açılır. `Yonetici` hesabı ayrı bir komutla oluşturulur.

Veri modelinde salonun fiziksel koltuk planı ile her etkinliğin koltuk kayıtları ayrı tutulur. Böylece aynı salondaki A12 koltuğunun müsaitliği her etkinlik için bağımsız izlenebilir. Ayakta bölümde ise yerler bölüm kapasitesi üzerinden takip edilir.

## Windows’ta çalıştırma

.NET 10 SDK ve SQL Server LocalDB gerekir. Projeyi klonlayın veya ZIP olarak indirip çıkartın. `EtkinlikBilet.slnx` dosyasının bulunduğu klasörü VS Code’da açın. PowerShell terminalinde aşağıdaki komutları çalıştırın.

```powershell
$api = ".\src\EtkinlikBilet.Api"
dotnet tool restore
dotnet restore
dotnet build
dotnet ef database update --project $api
```

Son komut, projedeki ilk migration’ı uygulayarak LocalDB üzerinde `EtkinlikBiletDb` veritabanını ve tablolarını oluşturur.

### Yönetici hesabını oluşturma

İlk kurulumda aşağıdaki komutları aynı terminalde çalıştırın. En az 10 karakterli, büyük ve küçük harf, rakam ve özel karakter içeren bir parola girin.

```powershell
$env:ETKINLIKBILET_ADMIN_ADI = "yonetici"
$sifre = Read-Host "Yönetici parolası" -AsSecureString
$env:ETKINLIKBILET_ADMIN_PAROLA = [System.Net.NetworkCredential]::new('', $sifre).Password

try {
    dotnet run --no-build --project $api -- --yonetici-olustur
} finally {
    Remove-Item Env:ETKINLIKBILET_ADMIN_PAROLA
}
```

### API’yi başlatma

```powershell
dotnet dev-certs https --trust
dotnet run --no-build --project $api --launch-profile https
```

Terminal açıkken `https://localhost:7073/api/durum` adresinden API’nin yanıtını görebilirsiniz.

## İlk hafta kontrolleri

API çalışırken proje klasöründe ikinci bir PowerShell terminali açın ve aşağıdaki komutu çalıştırın. Sorulduğunda oluşturduğunuz yönetici hesabının parolasını girin. Betik her çalıştırmada yerel veritabanına yeni bir deneme kullanıcısı ekler.

```powershell
.\scripts\Hafta1-Kontrol.ps1 -YoneticiAdi "yonetici"
```

İlk migration SQL Server LocalDB üzerinde uygulandı ve **13 kontrolün tamamı geçti**. Kayıt, giriş ve çıkış işlemlerinin yanı sıra yetki ayrımı da doğrulandı. Aynı yönetim adresinde normal kullanıcı `403`, yönetici `200` yanıtı aldı.

## Sonraki adım

Yönetici hesabıyla salon, bölüm, koltuk düzeni ve etkinlik tanımlama işlemleri geliştirilecek. Bilet fiyatları etkinliğin bölümlerine göre belirlenecek.
