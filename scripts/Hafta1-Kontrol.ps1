param(
    [string]$Adres = "https://localhost:7073",
    [string]$YoneticiAdi
)
$ErrorActionPreference = 'Stop'
if (([uri]$Adres).Scheme -ne 'https') { throw 'HTTPS adresi kullanın.' }

function Kontrol($Ad, $Kod, $Yol, $Oturum, $Veri, [switch]$Post, [switch]$Tokensiz) {
    $ayar = @{ Uri = "$Adres$Yol"; Method = 'GET'; WebSession = $Oturum; UseBasicParsing = $true }
    if ($Post) {
        $ayar.Method = 'POST'
        if (!$Tokensiz) {
            $csrf = Invoke-RestMethod "$Adres/api/hesap/csrf" -WebSession $Oturum
            $ayar.Headers = @{ 'X-CSRF-TOKEN' = $csrf.token }
        }
        if ($null -ne $Veri) {
            $ayar.ContentType = 'application/json; charset=utf-8'
            $ayar.Body = [Text.Encoding]::UTF8.GetBytes(($Veri | ConvertTo-Json -Compress))
        }
    }
    try { $cevap = Invoke-WebRequest @ayar; $durum = [int]$cevap.StatusCode }
    catch {
        if ($null -eq $_.Exception.Response) { throw }
        $durum = [int]$_.Exception.Response.StatusCode
    }
    if ($durum -ne $Kod) { throw "$Ad - beklenen $Kod, gelen $durum." }
    Write-Host "OK  $durum  $Ad"
    if ($cevap -and $cevap.Content) { return ($cevap.Content | ConvertFrom-Json) }
}

$oturum = New-Object Microsoft.PowerShell.Commands.WebRequestSession
$kimlik = [guid]::NewGuid().ToString('N')
$hesap = @{ kullaniciAdi = "demo$kimlik"; parola = "D!a7$kimlik" }
$null = Kontrol 'API çalışıyor' 200 '/api/durum' $oturum
$null = Kontrol 'Misafir hesabına erişemez' 401 '/api/hesap/ben' $oturum
$null = Kontrol 'CSRF kontrolü' 400 '/api/hesap/kayit' $oturum $hesap -Post -Tokensiz
$null = Kontrol 'Yeni kullanıcı' 201 '/api/hesap/kayit' $oturum $hesap -Post
$null = Kontrol 'Tekrarlanan kullanıcı adı' 400 '/api/hesap/kayit' $oturum $hesap -Post
$null = Kontrol 'Yanlış parola' 401 '/api/hesap/giris' $oturum @{kullaniciAdi=$hesap.kullaniciAdi; parola='Hatali!123'} -Post
$null = Kontrol 'Kullanıcı girişi' 204 '/api/hesap/giris' $oturum $hesap -Post
$ben = Kontrol 'Oturum bilgisi' 200 '/api/hesap/ben' $oturum
if ($ben.rol -ne 'Kullanici' -or $ben.kullaniciAdi -ne $hesap.kullaniciAdi) { throw 'Oturum bilgisi yanlış.' }
$null = Kontrol 'Kullanıcı yönetici alanına giremez' 403 '/api/yonetim/durum' $oturum
$null = Kontrol 'Çıkış' 204 '/api/hesap/cikis' $oturum $null -Post
$null = Kontrol 'Çıkıştan sonra oturum kapanır' 401 '/api/hesap/ben' $oturum

if ($YoneticiAdi) {
    $sifre = Read-Host 'Yönetici parolası' -AsSecureString
    $yonetici = @{ kullaniciAdi=$YoneticiAdi; parola=([System.Net.NetworkCredential]::new('', $sifre)).Password }
    $null = Kontrol 'Yönetici girişi' 204 '/api/hesap/giris' $oturum $yonetici -Post
    $null = Kontrol 'Yönetici erişimi' 200 '/api/yonetim/durum' $oturum
}


