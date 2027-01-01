# Downloads the prebuilt native ris_ktx2 library from the ris-ktx2-cpp GitHub releases
# into RisKtx2/runtimes/<rid>/native/.
#
# Usage: scripts/fetch-native.ps1 [-Version 0.2.0] [-Rids win-x64,linux-x64] [-Tag v0.2.0-dev.12] [-Repo luka712/ris-ktx2-cpp]
param(
    [string]$Version,
    [string[]]$Rids = @('linux-x64', 'linux-arm64', 'win-x64', 'win-arm64', 'osx-arm64'),
    [string]$Tag,
    [string]$Repo = 'luka712/ris-ktx2-cpp'
)
$ErrorActionPreference = 'Stop'

$root = Resolve-Path (Join-Path $PSScriptRoot '..')
$csproj = Join-Path $root 'RisKtx2/RisKtx2.csproj'
if (-not $Version) {
    $Version = ([xml](Get-Content $csproj)).Project.PropertyGroup.RisKtx2NativeVersion | Where-Object { $_ } | Select-Object -First 1
}
if (-not $Tag) { $Tag = "v$Version" }
$baseUrl = "https://github.com/$Repo/releases/download/$Tag"

$tmp = Join-Path ([System.IO.Path]::GetTempPath()) ([System.Guid]::NewGuid())
New-Item -ItemType Directory -Path $tmp | Out-Null
try {
    Write-Host "Fetching ris-ktx2-cpp $Tag from $Repo"
    $sums = Join-Path $tmp 'SHA256SUMS.txt'
    Invoke-WebRequest "$baseUrl/SHA256SUMS.txt" -OutFile $sums

    foreach ($rid in $Rids) {
        $archive = if ($rid -like 'win-*') { "ris_ktx2-$Tag-$rid.zip" } else { "ris_ktx2-$Tag-$rid.tar.gz" }
        Write-Host "  ${rid}: $archive"
        $file = Join-Path $tmp $archive
        Invoke-WebRequest "$baseUrl/$archive" -OutFile $file

        $line = Get-Content $sums | Where-Object { $_ -match ([regex]::Escape($archive) + '$') } | Select-Object -First 1
        if (-not $line) { throw "No checksum for $archive in SHA256SUMS.txt" }
        $expected = ($line -split '\s+')[0].ToLowerInvariant()
        $actual = (Get-FileHash $file -Algorithm SHA256).Hash.ToLowerInvariant()
        if ($expected -ne $actual) { throw "Checksum mismatch for $archive" }

        $extract = Join-Path $tmp $rid
        New-Item -ItemType Directory -Path $extract | Out-Null
        if ($archive -like '*.zip') { Expand-Archive $file -DestinationPath $extract } else { tar -xzf $file -C $extract }
        $pkg = Join-Path $extract "ris_ktx2-$Tag-$rid"
        if (-not (Test-Path $pkg)) { $pkg = $extract }

        $dest = Join-Path $root "RisKtx2/runtimes/$rid/native"
        if (Test-Path $dest) { Remove-Item $dest -Recurse -Force }
        New-Item -ItemType Directory -Path $dest | Out-Null
        switch -Wildcard ($rid) {
            'win-*' { Copy-Item (Join-Path $pkg 'bin/ris_ktx2.dll') $dest }
            'osx-*' { Copy-Item (Join-Path $pkg 'lib/libris_ktx2.dylib') $dest }
            default { Copy-Item (Join-Path $pkg 'lib/libris_ktx2.so') $dest }
        }
        $share = Join-Path $pkg 'share/ris_ktx2'
        if (Test-Path $share) {
            $licenses = Join-Path $root 'RisKtx2/runtimes/licenses'
            if (Test-Path $licenses) { Remove-Item $licenses -Recurse -Force }
            New-Item -ItemType Directory -Path $licenses -Force | Out-Null
            Copy-Item (Join-Path $share '*') $licenses -Recurse -Force
        }
    }
    Write-Host "Done: $(Join-Path $root 'RisKtx2/runtimes')"
}
finally {
    Remove-Item $tmp -Recurse -Force
}
