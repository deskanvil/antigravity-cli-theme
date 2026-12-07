param(
    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]]$AgyArgs
)

$ErrorActionPreference = 'Stop'
try { [Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false) } catch { }

$repoDir = $PSScriptRoot
$cacheDir = Join-Path $env:LOCALAPPDATA 'antigravity-cli-theme'
New-Item -ItemType Directory -Force -Path $cacheDir | Out-Null

# Locate agy CLI
$agy = (Get-Command agy -ErrorAction SilentlyContinue).Source
if (-not $agy) {
    $candidates = @(
        (Join-Path $env:LOCALAPPDATA 'agy\bin\agy.exe'),
        (Join-Path $env:USERPROFILE '.local\bin\agy.exe'),
        (Join-Path $env:LOCALAPPDATA 'Programs\Antigravity\bin\agy.exe'),
        (Join-Path $env:LOCALAPPDATA 'Programs\Antigravity\bin\agy.cmd'),
        (Join-Path $env:USERPROFILE '.gemini\antigravity\bin\agy.exe')
    )
    $agy = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
}
if (-not $agy) {
    Write-Host 'Could not find the Antigravity CLI (agy). Install it or add it to PATH first.' -ForegroundColor Red
    exit 1
}

# Generate local settings JSON pointing to statusline.py
$statuslinePy = Join-Path $repoDir 'statusline.py'
$settingsPath = Join-Path $cacheDir 'agy-settings.json'
$settingsObj = [ordered]@{
    colorScheme = 'terminal'
    statusLine  = [ordered]@{
        type               = 'command'
        command            = "python `"$statuslinePy`""
        enabled            = $true
        stack_with_default = $false
    }
}
$settingsJson = $settingsObj | ConvertTo-Json -Depth 4
[System.IO.File]::WriteAllText($settingsPath, $settingsJson, (New-Object System.Text.UTF8Encoding($false)))

# Compile agy-conpty-pop.exe on demand using built-in Windows .NET csc.exe
$popSrc = Join-Path $repoDir 'agy-conpty-pop.cs'
$popExe = Join-Path $cacheDir 'agy-conpty-pop.exe'
$needBuild = (-not (Test-Path -LiteralPath $popExe)) -or ((Get-Item -LiteralPath $popSrc).LastWriteTimeUtc -gt (Get-Item -LiteralPath $popExe).LastWriteTimeUtc)

if ($needBuild) {
    $csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
    if (-not (Test-Path -LiteralPath $csc)) {
        Write-Host 'Windows .NET Framework csc.exe not found; launching agy with statusline only.' -ForegroundColor Yellow
        $popExe = $null
    } else {
        if (Test-Path -LiteralPath $popExe) {
            $prevExe = "$popExe.prev"
            Remove-Item -LiteralPath $prevExe -Force -ErrorAction SilentlyContinue
            Rename-Item -LiteralPath $popExe -NewName 'agy-conpty-pop.exe.prev' -Force -ErrorAction SilentlyContinue
        }
        & $csc /nologo /optimize+ "/out:$popExe" $popSrc *> $null
        if (-not (Test-Path -LiteralPath $popExe)) {
            Write-Host 'Wrapper build failed; launching agy with statusline only.' -ForegroundColor Yellow
            $popExe = $null
        }
    }
}

$finalArgs = @('--settings', $settingsPath)
if ($AgyArgs) { $finalArgs += $AgyArgs }

# Set clean dark background (#131620) for this tab and restore on exit
[Console]::Write(([char]27) + ']11;#131620' + ([char]7))
[Console]::Out.Flush()
try {
    if ($popExe) {
        & $popExe $agy @finalArgs
    } else {
        & $agy @finalArgs
    }
} finally {
    [Console]::Write(([char]27) + ']111' + ([char]7))
    [Console]::Out.Flush()
}
