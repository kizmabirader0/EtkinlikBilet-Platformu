param(
    [string]$Adres = 'https://localhost:7073',
    [string]$YoneticiAdi = 'yonetici'
)
$ErrorActionPreference = 'Stop'
if (([uri]$Adres).Scheme -ne 'https') { throw 'HTTPS adresi kullanın.' }
$oturum = New-Object Microsoft.PowerShell.Commands.WebRequestSession
$deneme = [guid]::NewGuid().ToString('N').Substring(0, 10)
$script:sayac = 0

function Test-Istek($Metot, $Yol, $Beklenen, $Veri = $null, [switch]$Tokensiz) {
    $ayar = @{ Uri = "$Adres/api/$Yol"; Method = $Metot; WebSession = $oturum; UseBasicParsing = $true }
    if ($Metot -ne 'GET' -and !$Tokensiz) {
        $csrf = Invoke-RestMethod "$Adres/api/hesap/csrf" -WebSession $oturum
        $ayar.Headers = @{ 'X-CSRF-TOKEN' = $csrf.token }
    }
    if ($null -ne $Veri) {
        $ayar.ContentType = 'application/json; charset=utf-8'
        $ayar.Body = [Text.Encoding]::UTF8.GetBytes(($Veri | ConvertTo-Json -Depth 5 -Compress))
    }
    try {
        $cevap = Invoke-WebRequest @ayar
        $kod = [int]$cevap.StatusCode
        $icerik = $cevap.Content
    } catch {
        if ($null -eq $_.Exception.Response) { throw }
        $kod = [int]$_.Exception.Response.StatusCode
        $icerik = $_.ErrorDetails.Message
        if ($kod -eq 429 -and !$icerik -and $_.Exception.Response -is [System.Net.HttpWebResponse]) {
            $reader = [IO.StreamReader]::new($_.Exception.Response.GetResponseStream())
            try { $icerik = $reader.ReadToEnd() } finally { $reader.Dispose() }
        }
    }
    if ($kod -ne $Beklenen) { throw "$Metot $Yol - beklenen $Beklenen, gelen $kod. $icerik" }
    $script:sayac++
    Write-Host "OK $kod $Metot $Yol"
    if ($icerik -and ($kod -lt 300 -or $kod -eq 429)) {
        # Windows PowerShell 5.1 JSON dizisini tek nesne olarak döndürür.
        # Her iki PowerShell sürümünde de liste öğelerini tek tek ilet.
        $yanit = $icerik | ConvertFrom-Json
        foreach ($oge in $yanit) { $oge }
    }
}

$salonlar = 'yonetim/salonlar'
$etkinlikler = 'yonetim/etkinlikler'
$ad = "ömer.çelik$deneme"
$hesap = @{ kullaniciAdi = $ad; parola = 'Aa!9' + [guid]::NewGuid().ToString('N').Substring(0,4) }
$null = Test-Istek GET $salonlar 401
$null = Test-Istek POST hesap/kayit 400 @{kullaniciAdi=$ad; parola='Aa!9123'}
$null = Test-Istek POST hesap/kayit 201 $hesap
$buyuk = @{kullaniciAdi="ÖMER.ÇELİK$deneme"; parola=$hesap.parola}
$null = Test-Istek POST hesap/kayit 400 $buyuk
Test-Istek POST hesap/giris 204 $buyuk
$null = Test-Istek POST $salonlar 403 @{ad='Yetkisiz'}
$null = Test-Istek GET $etkinlikler 403
Test-Istek POST hesap/cikis 204

# Kilit testinde yalnızca bu çalıştırmada oluşturulan geçici hesabı kullan.
$yanlis = @{kullaniciAdi=$ad; parola='Yanlis!9'}
1..4 | ForEach-Object { $null = Test-Istek POST hesap/giris 401 $yanlis }
$kilit = Test-Istek POST hesap/giris 429 $yanlis
if ($kilit.kalanSaniye -lt 1 -or $kilit.kalanSaniye -gt 300 -or !$kilit.kilitBitisi) { throw 'Kilit bilgisi hatalı.' }
$null = Test-Istek POST hesap/giris 429 $hesap

$sifre = Read-Host 'Yönetici parolası' -AsSecureString
Test-Istek POST hesap/giris 204 @{kullaniciAdi=$YoneticiAdi; parola=([System.Net.NetworkCredential]::new('', $sifre)).Password}
$null = Test-Istek POST $salonlar 400 @{ad='CSRF'} -Tokensiz
$salon = Test-Istek POST $salonlar 201 @{ad="Deneme $deneme"}
$s = "$salonlar/$($salon.id)"
$null = Test-Istek PUT $s 200 @{ad="Salon $deneme"}
$null = Test-Istek GET $salonlar 200
$plan = @{ad='Tribün'; tur='Oturmali'; siralar=@(3,2)}
$tribun = Test-Istek POST "$s/bolumler" 201 $plan
$null = Test-Istek POST "$s/bolumler" 409 $plan
$null = Test-Istek POST "$s/bolumler" 400 @{ad='Hata';tur='Oturmali';siralar=@(3,0)}
$null = Test-Istek POST "$s/bolumler" 400 @{ad='Saha';tur='Ayakta';kapasite=50;siralar=@(2)}
$saha = Test-Istek POST "$s/bolumler" 201 @{ad='Saha';tur='Ayakta';kapasite=50}
$plan.siralar = @(3,2,1)
$null = Test-Istek PUT "$s/bolumler/$($tribun.id)" 200 $plan
$detay = Test-Istek GET $s 200
$yerler = $detay.bolumler[0].koltuklar
if ($yerler.Count -ne 6 -or $yerler[5].sira -ne 3 -or $detay.bolumler[1].koltuklar.Count -ne 0) { throw 'Salon planı hatalı.' }

$plan.ad = 'VIP Tribün'
$null = Test-Istek PUT "$s/bolumler/$($tribun.id)" 200 $plan
$yeniPlan = Test-Istek GET $s 200
if (($yerler.id -join ',') -ne ($yeniPlan.bolumler[0].koltuklar.id -join ',')) { throw 'Koltuk kimlikleri değişti.' }

$basla = [DateTimeOffset]::UtcNow.AddDays(10)
$veri = @{ad="Konser $deneme"; salonId=$salon.id; baslangic=$basla.ToString('o'); bitis=$basla.AddHours(2).ToString('o')}
$gecmis = $veri.Clone()
$gecmis.baslangic = [DateTimeOffset]::UtcNow.AddDays(-1).ToString('o')
$null = Test-Istek POST $etkinlikler 400 $gecmis
$hatali = $veri.Clone()
$hatali.bitis = $veri.baslangic
$null = Test-Istek POST $etkinlikler 400 $hatali
$hatali.Remove('bitis')
$null = Test-Istek POST $etkinlikler 400 $hatali
$konser = Test-Istek POST $etkinlikler 201 $veri
$null = Test-Istek POST $etkinlikler 409 $veri
$kesisen = $veri.Clone()
$kesisen.baslangic = $basla.AddHours(1).ToString('o')
$kesisen.bitis = $basla.AddHours(3).ToString('o')
$null = Test-Istek POST $etkinlikler 409 $kesisen
$null = Test-Istek DELETE $s 409
$e = "$etkinlikler/$($konser.id)"
$genel = "etkinlikler/$($konser.id)"
$oturma = "bolumler/$($tribun.id)"
$ayakta = "bolumler/$($saha.id)"
$ac = @{durum='Acik'}
$null = Test-Istek GET $genel 404
$null = Test-Istek PUT "$e/durum" 400 $ac
$veri.ad = "Gösteri $deneme"
$null = Test-Istek PUT $e 200 $veri
$null = Test-Istek PUT "$e/$ayakta" 400 @{satisKapasitesi=51;tabanFiyat=50}
$null = Test-Istek PUT "$e/$ayakta" 400 @{satisKapasitesi=40;tabanFiyat=-1}
$null = Test-Istek PUT "$e/$ayakta" 400 @{satisKapasitesi=40;tabanFiyat=50;koltukIdleri=@(1)}
Test-Istek PUT "$e/$ayakta" 204 @{satisKapasitesi=40;tabanFiyat=50}
$null = Test-Istek PUT "$e/$oturma" 400 @{satisKapasitesi=2;tabanFiyat=100;koltukIdleri=@($yerler[0].id,$yerler[0].id)}
$fiyat = @{satisKapasitesi=2;tabanFiyat=100.50;koltukIdleri=@($yerler[0].id,$yerler[2].id)}
Test-Istek PUT "$e/$oturma" 204 $fiyat
Test-Istek PUT "$e/$oturma" 204 $fiyat
$null = Test-Istek PUT "$s/$oturma" 409 @{ad='Tribün';tur='Oturmali';siralar=@(2)}
$null = Test-Istek GET $etkinlikler 200
$null = Test-Istek GET $e 200
$ikinciSalon = Test-Istek POST $salonlar 201 @{ad="Diğer $deneme"}
$baska = Test-Istek POST "$salonlar/$($ikinciSalon.id)/bolumler" 201 $plan
$null = Test-Istek PUT "$e/bolumler/$($baska.id)" 400 $fiyat

$null = Test-Istek DELETE "$s/$oturma" 409
$diger = $veri.Clone()
$diger.salonId = $ikinciSalon.id
$taslak = Test-Istek POST $etkinlikler 201 $diger
Test-Istek DELETE "$etkinlikler/$($taslak.id)" 204
Test-Istek DELETE "$salonlar/$($ikinciSalon.id)/bolumler/$($baska.id)" 204
Test-Istek DELETE "$salonlar/$($ikinciSalon.id)" 204
$null = Test-Istek GET "$salonlar/$($ikinciSalon.id)" 404

# Sınırda başlayan etkinlik geçerli, ilk etkinliğin içine kaydırılması geçersiz.
$veri.baslangic = $veri.bitis
$veri.bitis = $basla.AddHours(4).ToString('o')
$ikinci = Test-Istek POST $etkinlikler 201 $veri
$e2 = "$etkinlikler/$($ikinci.id)"
$null = Test-Istek PUT $e2 409 $kesisen
Test-Istek PUT "$e2/$oturma" 204 @{satisKapasitesi=6;tabanFiyat=250}
$ikinciDetay = Test-Istek GET $e2 200
if ($ikinciDetay.bolumler[0].tabanFiyat -ne 250) { throw 'İkinci fiyat hatalı.' }
Test-Istek DELETE "$e2/$oturma" 204
Test-Istek PUT "$e/durum" 204 $ac
try {
    $null = Test-Istek DELETE $e 409
    $null = Test-Istek PUT "$e/$oturma" 409 $fiyat
    $liste = @(Test-Istek GET etkinlikler 200)
    if ($konser.id -notin $liste.id -or $ikinci.id -in $liste.id) { throw 'Liste görünürlüğü hatalı.' }
    $son = Test-Istek GET $genel 200
    if ($son.bolumler.Count -ne 2 -or $son.bolumler[0].tabanFiyat -ne 100.50) { throw 'Bölüm fiyatları hatalı.' }
    $secim = @(Test-Istek GET "$genel/$oturma/koltuklar" 200)
    if ($secim.Count -ne 2 -or $secim[0].numara -ne 1 -or $secim[1].numara -ne 3 -or
        $secim[0].id -ne $yerler[0].id -or $secim[1].id -ne $yerler[2].id) {
        throw "Kısmi kontenjan hatalı. Beklenen koltuklar 1 ve 3. Gelen adet: $($secim.Count), numaralar: $($secim.numara -join ', ')."
    }
    $null = Test-Istek GET "$genel/$ayakta/koltuklar" 400
} finally {
    Test-Istek PUT "$e/durum" 204 @{durum='Kapali'}
}
$null = Test-Istek GET $genel 404
$null = Test-Istek DELETE $e 409
Test-Istek PUT "$e2/$oturma" 204 $fiyat
Test-Istek DELETE $e2 204
$null = Test-Istek GET $e2 404
Test-Istek POST hesap/cikis 204
Write-Host "$script:sayac kontrol geçti."

