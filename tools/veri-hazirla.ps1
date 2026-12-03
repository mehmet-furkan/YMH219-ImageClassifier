<#
.SYNOPSIS
  Eğitim veri setini indirir ve uygulamanın beklediği klasör yapısına hazırlar.

.DESCRIPTION
  TensorFlow'un herkese açık "flower_photos" veri setini (5 çiçek türü, ~3700 fotoğraf, CC-BY 2.0) indirir.
  Her türden ilk N fotoğrafı Türkçe adlı klasörlere kopyalar:
    veri\cicekler\Papatya, Karahindiba, Gül, Ayçiçeği, Lale
  Uygulamada "Modeli eğit" ile bu klasör seçilir.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File tools\veri-hazirla.ps1
  powershell -ExecutionPolicy Bypass -File tools\veri-hazirla.ps1 -KategoriBasina 300
#>
param(
    [int]$KategoriBasina = 150,
    [string]$Hedef = (Join-Path $PSScriptRoot "..\veri")
)

$ErrorActionPreference = "Stop"
$adres = "https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz"
$arsiv = Join-Path $Hedef "flower_photos.tgz"
$acik  = Join-Path $Hedef "flower_photos"
$cikti = Join-Path $Hedef "cicekler"

# Veri setindeki İngilizce klasör adı -> uygulamada görünecek kategori adı
$adlar = [ordered]@{
    "daisy"      = "Papatya"
    "dandelion"  = "Karahindiba"
    "roses"      = "Gül"
    "sunflowers" = "Ayçiçeği"
    "tulips"     = "Lale"
}

New-Item -ItemType Directory -Force $Hedef | Out-Null

if (-not (Test-Path $arsiv)) {
    Write-Host "İndiriliyor (~220 MB): $adres"
    Invoke-WebRequest $adres -OutFile $arsiv -UseBasicParsing
}
if (-not (Test-Path $acik)) {
    Write-Host "Arşiv açılıyor..."
    tar -xzf $arsiv -C $Hedef
}

foreach ($ingilizce in $adlar.Keys) {
    $klasor = Join-Path $cikti $adlar[$ingilizce]
    New-Item -ItemType Directory -Force $klasor | Out-Null
    $dosyalar = Get-ChildItem (Join-Path $acik $ingilizce) -Filter *.jpg | Sort-Object Name | Select-Object -First $KategoriBasina
    $dosyalar | Copy-Item -Destination $klasor -Force
    Write-Host ("{0,-12} {1} görüntü" -f $adlar[$ingilizce], $dosyalar.Count)
}

Copy-Item (Join-Path $acik "LICENSE.txt") (Join-Path $cikti "LISANS-flower_photos.txt") -Force
Write-Host "Hazır: $cikti"
