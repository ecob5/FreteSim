# Execute na raiz do repositorio, com o banco local pronto e vazio.
$ErrorActionPreference = 'Stop'
function Invoke-FreteSimSql([string]$Comando) {
    $Comando | docker compose exec -T banco sh -c 'export SQLCMDPASSWORD=$MSSQL_SA_PASSWORD; /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b'
    if ($LASTEXITCODE -ne 0) { throw 'Falha ao preparar o banco. Confira a mensagem do SQL Server.' }
}

Invoke-FreteSimSql 'CREATE DATABASE FreteSim;'
Invoke-FreteSimSql @"
USE FreteSim;
GO
:r /scripts/01-modelo.sql
GO
:r /scripts/02-verificar.sql
GO
"@

$senha = 'Fs9!' + [guid]::NewGuid().ToString('N')
Invoke-FreteSimSql @"
CREATE LOGIN fretesim_api WITH PASSWORD = '$senha';
GO
USE FreteSim;
CREATE USER fretesim_api FOR LOGIN fretesim_api;
ALTER ROLE db_datareader ADD MEMBER fretesim_api;
ALTER ROLE db_datawriter ADD MEMBER fretesim_api;
"@

$conexao = "Server=127.0.0.1,14333;Database=FreteSim;User Id=fretesim_api;Password=$senha;Encrypt=True;TrustServerCertificate=True;Connect Timeout=4"
@{ ConnectionStrings = @{ FreteSim = $conexao } } | ConvertTo-Json | dotnet user-secrets set --project FreteSim.Api
if ($LASTEXITCODE -ne 0) { throw 'Falha ao configurar o segredo local do projeto.' }
