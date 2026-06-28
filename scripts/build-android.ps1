[CmdletBinding()]
param(
    [switch]$InstallIfConnected
)

$ErrorActionPreference = "Stop"

$projectRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$projectRootText = $projectRoot.Path

if ($projectRootText -match "[^\u0000-\u007F]") {
    throw "Android AAPT2 can fail under non-ASCII project paths. Run this script from the ASCII junction path, for example C:\Users\ada\Desktop\FamilyQuestBuild\scripts\build-android.ps1."
}

Push-Location $projectRootText
try {
    dotnet publish -f net10.0-android -c Release

    $apk = Get-ChildItem -File "bin\Release\net10.0-android\publish\*-Signed.apk" |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1

    if (-not $apk) {
        throw "Signed APK was not found under bin\Release\net10.0-android\publish."
    }

    Write-Host "APK: $($apk.FullName)"
    Write-Host ("Size: {0:N2} MB" -f ($apk.Length / 1MB))

    if (-not $InstallIfConnected) {
        return
    }

    $adb = "C:\Program Files (x86)\Android\android-sdk\platform-tools\adb.exe"
    if (-not (Test-Path $adb)) {
        throw "adb.exe was not found at $adb."
    }

    $devices = & $adb devices -l
    $deviceLine = $devices | Where-Object { $_ -match "\sdevice\s" } | Select-Object -First 1

    if (-not $deviceLine) {
        Write-Host "No authorized Android device is connected. Skipping install."
        return
    }

    & $adb install -r $apk.FullName
    & $adb shell monkey -p "com.sork.familyquest" -c "android.intent.category.LAUNCHER" 1
}
finally {
    Pop-Location
}
