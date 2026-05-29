# Runs CreateDatabase.sql on server (localdb)\MSSQLLocalDB
# Usage:  powershell -ExecutionPolicy Bypass -File FlowerShop\Database\RunCreate.ps1

$ErrorActionPreference = 'Stop'
$scriptPath = Join-Path $PSScriptRoot 'CreateDatabase.sql'
$sql = Get-Content -Path $scriptPath -Raw -Encoding UTF8

# Split script into batches by GO separator
$batches = [System.Text.RegularExpressions.Regex]::Split($sql, '(?im)^\s*GO\s*$')

# Connect to master to create the database
$connString = 'Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True'
$conn = New-Object System.Data.SqlClient.SqlConnection $connString
$conn.Open()
Write-Host 'Connected to (localdb)\MSSQLLocalDB'

foreach ($batch in $batches) {
    $text = $batch.Trim()
    if ([string]::IsNullOrWhiteSpace($text)) { continue }
    try {
        $cmd = $conn.CreateCommand()
        $cmd.CommandText = $text
        $cmd.CommandTimeout = 60
        [void]$cmd.ExecuteNonQuery()
    }
    catch {
        Write-Warning ('Batch error: ' + $_.Exception.Message)
    }
}

$conn.Close()
Write-Host 'Done. Database FLOWER_SHOP created/updated.'
