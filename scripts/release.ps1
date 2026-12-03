# Устарело: точка входа перенесена в docs\devops\script.ps1.
# Оставлено для совместимости со старыми командами (.\scripts\release.ps1 ...).
$solutionRoot = Split-Path -Parent $PSScriptRoot
$target = Join-Path $solutionRoot 'docs\devops\script.ps1'
if (-not (Test-Path -LiteralPath $target)) {
    throw "Release script not found: $target"
}

& $target @args
if ($null -ne $LASTEXITCODE -and $LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}
