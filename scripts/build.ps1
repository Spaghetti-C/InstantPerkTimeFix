param(
    [Parameter(Mandatory=$true)][string]$GameManagedDir,
    [Parameter(Mandatory=$true)][string]$HarmonyPath
)
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
dotnet build (Join-Path $projectRoot 'InstantPerkTimeFix.csproj') -c Release "-p:GameManagedDir=$GameManagedDir" "-p:HarmonyPath=$HarmonyPath"
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
$packageDir = Join-Path $projectRoot 'artifacts\InstantPerkTimeFix'
New-Item -ItemType Directory -Force $packageDir | Out-Null
Copy-Item -LiteralPath (Join-Path $projectRoot 'bin\Release\netstandard2.1\InstantPerkTimeFix.dll') -Destination $packageDir
Copy-Item -LiteralPath (Join-Path $projectRoot 'mod\info.ini') -Destination $packageDir
Copy-Item -LiteralPath (Join-Path $projectRoot 'README.md') -Destination $packageDir
Compress-Archive -LiteralPath $packageDir -DestinationPath (Join-Path $projectRoot 'artifacts\InstantPerkTimeFix-v0.1.0.zip') -Force
