# ==============================================================================
# FIRAT ÜNİVERSİTESİ TEKNOLOJİ FAKÜLTESİ - YAZILIM MÜHENDİSLİĞİ BÖLÜMÜ
# YMH219 Nesne Tabanlı Programlama Dönem Projesi (ARALIK - 2026)
# PROJE: Optik Mağazası Otomasyonu (Stitch Luxury-Clinical UI)
# ÖĞRENCİ: 225541606 Ahmed AL HAMED | GitHub: AHMEDMOM1
# DANIŞMANLAR: Dr. Öğr. Üyesi V. Cem BAYDOĞAN & Arş. Gör. Beyzanur DURMUŞ
# ==============================================================================
# DOSYA: installer/Build-Setup.ps1
# AMAÇ: .NET 8.0 WinForms projesini yayınlama ve Inno Setup ile kurulum (.exe) oluşturma.
# ==============================================================================

$ErrorActionPreference = "Stop"

Write-Host "----------------------------------------------------------------" -ForegroundColor Cyan
Write-Host "   Optik Mağazası Otomasyonu - Kurulum Paketi Hazırlama Aracı   " -ForegroundColor Cyan
Write-Host "----------------------------------------------------------------" -ForegroundColor Cyan

# 1. Dizin ve Dosya Yollarının Belirlenmesi
$ProjectRoot = Get-Item "$PSScriptRoot\.."
$CsprojPath = Join-Path $ProjectRoot.FullName "OptikOtomasyonu\OptikOtomasyonu.csproj"
$PublishDir = Join-Path $ProjectRoot.FullName "publish"
$IssFilePath = Join-Path $PSScriptRoot "OptikMagazasi_Setup.iss"
$OutputFolder = Join-Path $PSScriptRoot "Output"

# 2. .NET 8.0 Publish İşlemi (Self-Contained Windows x64)
Write-Host "[1/3] Proje derleniyor ve yayınlanıyor (dotnet publish)..." -ForegroundColor Yellow
try {
    # Mevcut publish klasörünü temizle
    if (Test-Path $PublishDir) {
        Remove-Item -Path $PublishDir -Recurse -Force
    }

    # Bağımsız (Self-Contained) Windows x64 sürümünü oluştur
    dotnet publish $CsprojPath `
        -c Release `
        -r win-x64 `
        --self-contained true `
        -p:PublishSingleFile=true `
        -p:PublishReadyToRun=true `
        -p:IncludeNativeLibrariesForSelfExtract=true `
        -o $PublishDir

    Write-Host "BAŞARILI: Proje '$PublishDir' dizinine yayınlandı." -ForegroundColor Green
}
catch {
    Write-Host "HATA: .NET Publish işlemi başarısız oldu!" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor White
    exit 1
}

# 3. Inno Setup Derleyicisini (ISCC.exe) Tespit Etme
Write-Host "[2/3] Inno Setup 6 derleyicisi (ISCC.exe) aranıyor..." -ForegroundColor Yellow
$InnoSearchPaths = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles}\Inno Setup 6\ISCC.exe",
    "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
)

$IsccPath = $null
foreach ($path in $InnoSearchPaths) {
    if (Test-Path $path) {
        $IsccPath = $path
        break
    }
}

if (-not $IsccPath) {
    Write-Host "HATA: Inno Setup 6 sistemde bulunamadı!" -ForegroundColor Red
    Write-Host "Lütfen Inno Setup 6'yı indirin ve kurun: https://jrsoftware.org/isdl.php" -ForegroundColor White
    Write-Host "Kurulumdan sonra bu betiği tekrar çalıştırın." -ForegroundColor White
    exit 1
}
Write-Host "BAŞARILI: Derleyici bulundu: $IsccPath" -ForegroundColor Green

# 4. Inno Setup Script Derleme (.iss -> .exe)
Write-Host "[3/3] Kurulum dosyası (.exe) oluşturuluyor..." -ForegroundColor Yellow
if (-not (Test-Path $IssFilePath)) {
    Write-Host "HATA: '$IssFilePath' dosyası bulunamadı! Lütfen .iss dosyasının installer/ klasöründe olduğundan emin olun." -ForegroundColor Red
    exit 1
}

# Çıktı klasörünü oluştur
if (-not (Test-Path $OutputFolder)) {
    New-Item -ItemType Directory -Path $OutputFolder | Out-Null
}

try {
    # ISCC.exe ile derleme işlemini başlat
    & $IsccPath $IssFilePath

    Write-Host "----------------------------------------------------------------" -ForegroundColor Cyan
    Write-Host "İŞLEM TAMAMLANDI: Kurulum paketi başarıyla oluşturuldu." -ForegroundColor Green
    Write-Host "Konum: $OutputFolder\OptikMagazasiOtomasyonu_Setup.exe" -ForegroundColor White
    Write-Host "----------------------------------------------------------------" -ForegroundColor Cyan
}
catch {
    Write-Host "HATA: Inno Setup derleme sırasında bir hata oluştu!" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor White
    exit 1
}

# Kullanıcıya bilgi ver
Write-Host "YMH219 Final Sunumu için hazırsınız. GitHub commit öncesi raporu kontrol etmeyi unutmayın." -ForegroundColor Gray
