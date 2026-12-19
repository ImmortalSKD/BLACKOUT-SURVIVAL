[CmdletBinding()]
param([switch]$Windows, [switch]$Android, [switch]$NoGraphics, [switch]$FullPrologue)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root 'BLACKOUT'
$version = ((Get-Content -LiteralPath "$project/ProjectSettings/ProjectVersion.txt" -TotalCount 1) -split ' ')[1]
$editor = Join-Path $env:ProgramFiles "Unity/Hub/Editor/$version/Editor/Unity.exe"
$logs = Join-Path $root 'AI_COORDINATION/reports/logs'
$stamp = Get-Date -Format yyyyMMdd-HHmmss
New-Item -ItemType Directory -Path $logs -Force | Out-Null

function Invoke-BlackoutCheck {
    param([string]$Label,[string]$Options,[switch]$Test)
    $base = Join-Path $logs "verify-$stamp-$Label"
    $arguments = "-batchmode -projectPath `"$project`" -logFile `"$base.log`" $Options"
    if ($Test) {
        $arguments += " -runTests -testPlatform $Label -testResults `"$base.xml`""
    } else {
        $arguments += ' -quit'
    }
    Write-Output "Running $Label"
    $child = Start-Process -FilePath $editor -ArgumentList $arguments -WindowStyle Hidden -PassThru -Wait
    if ($child.ExitCode -ne 0) { throw "$Label failed ($($child.ExitCode)). See $base.log" }
    if ($Test) {
        [xml]$xml = Get-Content -LiteralPath "$base.xml" -Raw
        $run = $xml.'test-run'
        if ($run.result -ne 'Passed' -or [int]$run.total -lt 1 -or [int]$run.passed -ne [int]$run.total) {
            throw "Incomplete suite. See $base.xml"
        }
        Write-Output "$Label passed $($run.passed) of $($run.total)"
    }
    Write-Output "$base.log"
}

Invoke-BlackoutCheck -Label EditMode -Options '-nographics -buildTarget Win64' -Test
$renderer = if ($NoGraphics) { '-nographics' } else { '-force-d3d11' }
if ($FullPrologue) { $renderer += ' -fullPrologue' }
Invoke-BlackoutCheck -Label PlayMode -Options $renderer -Test
if ($Windows) {
    Invoke-BlackoutCheck -Label Windows -Options '-nographics -buildTarget Win64 -executeMethod Blackout.EditorTools.PlayerBuild.Windows'
}
if ($Android) {
    Invoke-BlackoutCheck -Label Android -Options '-nographics -buildTarget Android -executeMethod Blackout.EditorTools.PlayerBuild.Android'
}
