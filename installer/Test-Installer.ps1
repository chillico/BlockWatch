<#
.SYNOPSIS
    Installs the BlockWatch installer silently, asserts it laid everything out correctly,
    uninstalls it, and asserts it cleaned up after itself.

.DESCRIPTION
    Run against a built installer to catch the failures that are invisible until a real
    user hits them: a shortcut pointing at nothing, a missing Add/Remove Programs entry,
    or files left behind after an uninstall.

    Exits non-zero on the first failed assertion so CI fails the build.

    This INSTALLS AND UNINSTALLS BlockWatch on the machine it runs on. It is meant for a
    throwaway CI runner. Running it on a machine with BlockWatch already installed will
    remove that install.

.PARAMETER SetupExe
    Path to BlockWatch-Setup-<version>.exe.

.PARAMETER ExpectedVersion
    Version string that must appear in the Add/Remove Programs entry.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $SetupExe,
    [Parameter(Mandatory)] [string] $ExpectedVersion
)

$ErrorActionPreference = 'Stop'

# Must match AppId in BlockWatch.iss. Inno appends _is1 to form the registry key name.
$appId = '{ACBB9F53-C6D3-486B-8793-615D3C60882F}'
$uninstallKey = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\${appId}_is1"

$installDir = Join-Path $env:LOCALAPPDATA 'Programs\BlockWatch'
$startMenu = Join-Path $env:APPDATA 'Microsoft\Windows\Start Menu\Programs\BlockWatch'
$desktopLnk = Join-Path ([Environment]::GetFolderPath('Desktop')) 'BlockWatch.lnk'
$settings = Join-Path $env:APPDATA 'BlockWatch\settings.json'

$failures = 0
function Assert([string] $Label, [bool] $Condition, [string] $Detail = '') {
    if ($Condition) {
        Write-Host "  PASS  $Label"
    } else {
        Write-Host "  FAIL  $Label $(if ($Detail) { "-> $Detail" })"
        $script:failures++
    }
}

# Inno's uninstaller relaunches itself from a temp copy, so the process we start exits
# before the work is finished. Poll the filesystem for the real answer.
function Wait-Until([scriptblock] $Condition, [int] $TimeoutSeconds = 90) {
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while (-not (& $Condition) -and (Get-Date) -lt $deadline) { Start-Sleep -Seconds 2 }
    return (& $Condition)
}

Write-Host "=== installing $SetupExe ==="
Start-Process $SetupExe -ArgumentList '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', '/TASKS=desktopicon' -Wait
[void](Wait-Until { Test-Path (Join-Path $installDir 'BlockWatch.exe') })

Assert 'app installed' (Test-Path (Join-Path $installDir 'BlockWatch.exe')) $installDir
Assert 'uninstaller present' (Test-Path (Join-Path $installDir 'unins000.exe')) $installDir
Assert 'Start menu shortcut' (Test-Path (Join-Path $startMenu 'BlockWatch.lnk')) $startMenu
Assert 'Start menu uninstall shortcut' (Test-Path (Join-Path $startMenu 'Uninstall BlockWatch.lnk')) $startMenu
Assert 'desktop shortcut (task selected)' (Test-Path $desktopLnk) $desktopLnk

# A shortcut that exists but points nowhere still looks installed and fails on click.
if (Test-Path $desktopLnk) {
    $shell = New-Object -ComObject WScript.Shell
    $target = $shell.CreateShortcut($desktopLnk).TargetPath
    Assert 'desktop shortcut resolves to the exe' (Test-Path $target) $target
    Assert 'desktop shortcut targets the install dir' ($target -like "$installDir*") $target
}

if (Test-Path $uninstallKey) {
    $entry = Get-ItemProperty $uninstallKey
    Assert 'Add/Remove entry present' $true
    Assert "Add/Remove version is $ExpectedVersion" ($entry.DisplayVersion -eq $ExpectedVersion) $entry.DisplayVersion
    Assert 'Add/Remove publisher set' ($entry.Publisher -eq 'Chillico Enterprises') $entry.Publisher
} else {
    Assert 'Add/Remove entry present' $false $uninstallKey
}

# Simulate a user who has changed settings, to prove the uninstaller leaves data alone.
New-Item -ItemType Directory -Force (Split-Path $settings) | Out-Null
'{ "ChimeEnabled": true, "FlashTaskbarEnabled": true }' | Set-Content $settings -Encoding utf8

Write-Host "=== uninstalling ==="
Start-Process (Join-Path $installDir 'unins000.exe') -ArgumentList '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART' -Wait
[void](Wait-Until { -not (Test-Path $installDir) })

Assert 'install dir removed' (-not (Test-Path $installDir)) $installDir
Assert 'Start menu group removed' (-not (Test-Path $startMenu)) $startMenu
Assert 'desktop shortcut removed' (-not (Test-Path $desktopLnk)) $desktopLnk
Assert 'Add/Remove entry removed' (-not (Test-Path $uninstallKey)) $uninstallKey
Assert 'user settings preserved' (Test-Path $settings) $settings

Write-Host ''
if ($failures -gt 0) {
    Write-Host "$failures check(s) FAILED"
    exit 1
}
Write-Host 'All installer checks passed.'
