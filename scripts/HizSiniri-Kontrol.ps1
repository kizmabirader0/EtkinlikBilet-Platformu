# Yerel geliştirme API'sini yeni başlattıktan sonra tek başına çalıştırın.
param([string]$Adres = 'https://localhost:7073')
$ErrorActionPreference = 'Stop'
$uri = [uri]$Adres
if (!$uri.IsLoopback -or $uri.Scheme -ne 'https') { throw 'Yalnızca yerel HTTPS adresi kullanın.' }

# Boş istekler hesap oluşturmaz ve kimseyi kilitlemez. Kota, CSRF doğrulamasından önce işler.
foreach ($yol in 'giris','kayit') {
    $limit = if ($yol -eq 'giris') { 15 } else { 10 }
    for ($i = 1; $i -le $limit + 1; $i++) {
        $kod = 0
        try {
            $cevap = Invoke-WebRequest "$Adres/api/hesap/$yol" -Method Post -UseBasicParsing
            $kod = [int]$cevap.StatusCode
        } catch {
            if (!$_.Exception.Response) { throw }
            $kod = [int]$_.Exception.Response.StatusCode
        }
        $beklenen = if ($i -gt $limit) { 429 } else { 400 }
        if ($kod -ne $beklenen) { throw "$yol deneme $i - beklenen $beklenen, gelen $kod" }
    }
    Write-Host "OK $yol - $limit istekten sonra HTTP 429"
}
