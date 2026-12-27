$ErrorActionPreference="Stop"
$mono="C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Data\MonoBleedingEdge\bin\mono.exe"
Push-Location $PSScriptRoot
try {
    & $mono "$(Split-Path $mono)\..\lib\mono\4.5\mcs.exe" Tests.cs Assets/Echo.cs
    if ($LASTEXITCODE) {throw "Compile failed"}
    & $mono Tests.exe
    if ($LASTEXITCODE) {throw "Tests failed"}
} finally { Pop-Location }

