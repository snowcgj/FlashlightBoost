$ErrorActionPreference = 'Stop'
Set-Location "$PSScriptRoot/.."
$framework = "$env:windir\Microsoft.NET\Framework64\v4.0.30319"
function Restore-References($id, $version, $sha, $folder, $prefix, $names) {
    $file = "$id.$version.nupkg"
    $cache = Join-Path $PWD "work/cache/$file"
    $dest = Join-Path $PWD "work/refs/$folder"
    New-Item -ItemType Directory -Force $dest,work/cache | Out-Null
    if (!(Test-Path $cache)) {
        Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/$id/$version/$file" -OutFile "$cache.tmp"
        if ((Get-FileHash "$cache.tmp").Hash -ne $sha) { throw "Invalid download: $file" }
        Move-Item "$cache.tmp" $cache
    }
    if ((Get-FileHash $cache).Hash -ne $sha) { throw "Invalid cache: $file" }
    $zip = [IO.Compression.ZipFile]::OpenRead($cache)
    try {
        foreach ($name in $names) {
            $entry = $zip.GetEntry("$prefix/$name.dll")
            if (!$entry) { throw "Missing reference $name" }
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry,"$dest/$name.dll",$true)
        }
    } finally { $zip.Dispose() }
}
Restore-References owml 2.16.3 99ED184129484673547E77E32AC8D48E7B45FA9EAE289C20963A63874B5F30F6 owml lib/net48 @('OWML.Common','OWML.ModHelper')
Restore-References outerwildsgamelibs 1.1.16.1372 FB57C0BBEBBF0B69130FF93BB95E567ED24DBF4A8139CF0BF7245696F6E6C647 game lib @('mscorlib','System','System.Core','netstandard','Assembly-CSharp','UnityEngine','UnityEngine.CoreModule','Unity.InputSystem')
& "$framework/MSBuild.exe" FlashlightBoost.csproj /nologo /v:minimal /p:CodePage=65001
if ($LASTEXITCODE) { throw 'Build failed' }
& ./tests/Test.ps1
Set-Location "$PSScriptRoot/.."
$m = Get-Content bin/manifest.json -Raw | ConvertFrom-Json
if ($m.uniqueName -cne 'snowcgj.FlashlightBoost' -or $m.filename -cne 'FlashlightBoost.dll' -or $m.version -notmatch '^\d+\.\d+\.\d+$') { throw 'Unexpected manifest' }
$config = Get-Content bin/default-config.json -Raw | ConvertFrom-Json
if (!$config.enabled -or $config.settings.'增强切换键'.value -ne 'F8') { throw 'Unexpected defaults' }
$files = @('manifest.json','default-config.json','FlashlightBoost.dll','LICENSE')
New-Item -ItemType Directory -Force dist | Out-Null
$path = Join-Path $PWD "dist/$($m.uniqueName).zip"
$zip = [IO.Compression.ZipArchive]::new([IO.File]::Create($path),[IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($file in $files) {
        $source = if ($file -eq 'LICENSE') { "$PWD/LICENSE" } else { "$PWD/bin/$file" }
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$source,$file)
    }
} finally { $zip.Dispose() }
$zip = [IO.Compression.ZipFile]::OpenRead($path)
try {
    if ($zip.Entries.Count -ne 4 -or (Compare-Object $files $zip.Entries.FullName -CaseSensitive)) { throw 'Invalid ZIP layout' }
    foreach ($entry in $zip.Entries) {
        $stream = $entry.Open()
        try { $hash = (Get-FileHash -InputStream $stream).Hash } finally { $stream.Dispose() }
        $source = if ($entry.Name -eq 'LICENSE') { 'LICENSE' } else { "bin/$($entry.Name)" }
        if ($hash -ne (Get-FileHash $source).Hash) { throw "Corrupt entry $source" }
    }
} finally { $zip.Dispose() }
Write-Host "Verified $path for v$($m.version)"
