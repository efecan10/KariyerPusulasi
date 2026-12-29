$ErrorActionPreference = 'Stop'
$repoPath = Split-Path $PSScriptRoot -Parent
$sdkVersion = (Get-Content (Join-Path $repoPath 'global.json') -Raw | ConvertFrom-Json).sdk.version
$sdkPath = Join-Path $repoPath '.sdk'
$localPath = Join-Path $repoPath '.local'
New-Item -ItemType Directory -Force -Path $localPath | Out-Null
$metadata = Invoke-RestMethod 'https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json' -TimeoutSec 60
$sdk = @($metadata.releases | ForEach-Object { $_.sdks } | Where-Object version -EQ $sdkVersion)[0]
if (-not $sdk) { throw 'Sabitlenmiş SDK resmi sürüm listesinde bulunamadı.' }
$package = @($sdk.files | Where-Object { $_.rid -eq 'win-x64' -and $_.name -like '*.zip' })[0]
if (-not $package -or -not $package.url.StartsWith('https://builds.dotnet.microsoft.com/')) {
    throw 'Resmi Windows x64 SDK paketi bulunamadı.'
}
$archive = Join-Path $localPath 'dotnet-sdk.zip'
if (-not (Test-Path -LiteralPath $archive) -or
    (Get-FileHash -LiteralPath $archive -Algorithm SHA512).Hash -ne $package.hash) {
    Invoke-WebRequest $package.url -OutFile $archive -TimeoutSec 300
}
if ((Get-FileHash -LiteralPath $archive -Algorithm SHA512).Hash -ne $package.hash) {
    throw 'SDK SHA512 doğrulaması başarısız.'
}
if (Test-Path -LiteralPath $sdkPath) {
    throw '.sdk zaten var. Çalışan SDK süreçlerini kapatın; eski klasörü proje içinde farklı bir ada taşıdıktan sonra tekrar deneyin.'
}
$stagingPath = Join-Path $localPath ('sdk-staging-' + [Guid]::NewGuid().ToString('N'))
Write-Host 'SHA512 doğrulandı. SDK geçici klasöre açılıyor; işlem bitmeden derleme başlatmayın.'
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::ExtractToDirectory($archive, $stagingPath)
$requiredFile = Join-Path $stagingPath "sdk\$sdkVersion\Sdks\Microsoft.NET.Sdk\codestyle\cs\build\Microsoft.CodeAnalysis.CSharp.CodeStyle.targets"
if (-not (Test-Path -LiteralPath $requiredFile)) { throw 'SDK dosyaları tamamlanamadı.' }
$repoBoundary = [IO.Path]::GetFullPath($repoPath) + [IO.Path]::DirectorySeparatorChar
if (-not [IO.Path]::GetFullPath($stagingPath).StartsWith($repoBoundary) -or
    -not [IO.Path]::GetFullPath($sdkPath).StartsWith($repoBoundary)) { throw 'Proje klasörü sınır kontrolü başarısız.' }
Move-Item -LiteralPath $stagingPath -Destination $sdkPath
& (Join-Path $sdkPath 'dotnet.exe') --version
if ($LASTEXITCODE -ne 0) { throw 'Yerel SDK çalıştırılamadı.' }
Write-Host 'SDK yalnızca bu projenin .sdk klasörüne kuruldu; PATH ve sistem kurulumu değiştirilmedi.'
