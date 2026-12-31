<#
.SYNOPSIS
Creates the six DDD-CQRS databases, one SQL login per service, and optional sample data.

.EXAMPLE
.\setup.ps1
Uses Windows sign-in on the local default SQL Server.

.EXAMPLE
.\setup.ps1 -Server "localhost,1433" -User sa -SampleData
Asks for the sa password, for example for SQL Server in Docker, and adds the sample data.
#>
[CmdletBinding()]
param(
    [string]$Server = 'localhost',
    [string]$User,
    [securestring]$Password,
    [switch]$SampleData,
    [switch]$ResetPasswords
)

$ErrorActionPreference = 'Stop'

$services = [ordered]@{
    auth_service               = 'Identity'
    user_directory_service     = 'Identity'
    configuration_service      = 'Identity'
    content_service            = 'Content'
    static_data_service        = 'Content'
    property_service           = 'Property'
    document_service           = 'Document'
    api_key_service            = 'ApiKey'
    company_enrichment_service = 'Enrichment'
}

function New-Password {
    $bytes = New-Object byte[] 24
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $rng.GetBytes($bytes)
    $rng.Dispose()
    'Aa1' + ([BitConverter]::ToString($bytes) -replace '-', '')
}

function Invoke-SqlFile([string]$Name, [hashtable]$Variables = @{}) {
    Write-Host "Running $Name"
    $sql = [IO.File]::ReadAllText((Join-Path $PSScriptRoot $Name))
    foreach ($key in $Variables.Keys) { $sql = $sql.Replace('$(' + $key + ')', $Variables[$key]) }
    foreach ($batch in [regex]::Split($sql, '(?im)^\s*GO\s*$')) {
        if ([string]::IsNullOrWhiteSpace($batch)) { continue }
        $command = $connection.CreateCommand()
        $command.CommandText = $batch
        $command.CommandTimeout = 300
        [void]$command.ExecuteNonQuery()
    }
}

$builder = New-Object System.Data.SqlClient.SqlConnectionStringBuilder
$builder['Data Source'] = $Server
$builder['Initial Catalog'] = 'master'
if ($User) {
    if (-not $Password) { $Password = Read-Host "Password for $User" -AsSecureString }
    $builder['User ID'] = $User
    $builder['Password'] = (New-Object System.Net.NetworkCredential('', $Password)).Password
}
else {
    $builder['Integrated Security'] = $true
}

$connection = New-Object System.Data.SqlClient.SqlConnection $builder.ConnectionString
$connection.Open()
try {
    $check = $connection.CreateCommand()
    $check.CommandText = 'SELECT name FROM sys.sql_logins'
    $existing = @()
    $reader = $check.ExecuteReader()
    while ($reader.Read()) { $existing += $reader.GetString(0) }
    $reader.Close()

    $variables = @{ ResetPasswords = [string][int][bool]$ResetPasswords }
    foreach ($name in $services.Keys) { $variables["${name}_password"] = New-Password }

    Invoke-SqlFile '01-create-databases.sql'
    Invoke-SqlFile '02-service-logins.sql' $variables
    if ($SampleData) { Invoke-SqlFile '03-sample-data.sql' }

    Write-Host "`nDone. Connection strings for ConnectionStrings:DefaultConnection are shown once, so save them somewhere safe and never commit them."
    foreach ($name in $services.Keys) {
        if (($existing -contains $name) -and -not $ResetPasswords) {
            Write-Host "$name : unchanged (use -ResetPasswords for a new password)"
        }
        else {
            Write-Host "$name : Server=$Server;Database=$($services[$name]);User ID=$name;Password=$($variables["${name}_password"]);TrustServerCertificate=True"
        }
    }

    $mode = $connection.CreateCommand()
    $mode.CommandText = "SELECT CAST(SERVERPROPERTY('IsIntegratedSecurityOnly') AS int)"
    if ($mode.ExecuteScalar() -eq 1) {
        Write-Warning 'This server only allows Windows sign-in, so the service logins cannot connect yet. Turn on "SQL Server and Windows Authentication mode" and restart SQL Server.'
    }
}
finally {
    $connection.Dispose()
}
