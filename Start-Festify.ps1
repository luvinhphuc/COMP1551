$ErrorActionPreference = 'Stop'
# resolve the project from the script directory to allow launching from another folder
dotnet run --project (Join-Path $PSScriptRoot 'Festify/Festify.csproj') --no-restore
exit $LASTEXITCODE
