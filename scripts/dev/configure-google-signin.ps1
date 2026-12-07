param(
    [Parameter(Mandatory = $true)][string]$SyntheticStore,
    [Parameter(Mandatory = $true)][string]$WebDll,
    [string]$Dotnet = 'dotnet'
)

$ErrorActionPreference = 'Stop'
$names = @('DOTNET_ENVIRONMENT', 'ASPNETCORE_ENVIRONMENT', 'SyntheticDemo', 'SyntheticAccounts',
    'SyntheticStore', 'Authentication__Google__Enabled', 'Authentication__Google__ClientId',
    'Authentication__Google__ClientSecret')
$previous = @{}
foreach ($name in $names) { $previous[$name] = [Environment]::GetEnvironmentVariable($name, 'Process') }
$pointer = [IntPtr]::Zero
$locationPushed = $false
try {
    if ($PSVersionTable.PSVersion.Major -lt 7) {
        Write-Host 'Can PowerShell 7 (pwsh). Hay mo pwsh va chay lai launcher.'
        exit 1
    }
    if (-not [IO.Path]::IsPathFullyQualified($SyntheticStore) -or
        -not (Test-Path -LiteralPath $SyntheticStore -PathType Container) -or
        -not [IO.Path]::IsPathFullyQualified($WebDll) -or
        -not (Test-Path -LiteralPath $WebDll -PathType Leaf)) {
        throw 'invalid paths'
    }
    $id = Read-Host 'Google ClientId (nhap kin)' -AsSecureString
    $secret = Read-Host 'Google ClientSecret (nhap kin)' -AsSecureString
    if ($id.Length -eq 0 -or $secret.Length -eq 0) { throw 'empty credentials' }
    $env:DOTNET_ENVIRONMENT = 'Development'
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:SyntheticDemo = 'true'
    $env:SyntheticAccounts = 'true'
    $env:SyntheticStore = $SyntheticStore
    $env:Authentication__Google__Enabled = 'true'
    $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($id)
    $env:Authentication__Google__ClientId = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer)
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer)
    $pointer = [IntPtr]::Zero
    $pointer = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($secret)
    $env:Authentication__Google__ClientSecret = [Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer)
    [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer)
    $pointer = [IntPtr]::Zero
    Write-Host 'Dang khoi dong. Mo https://localhost:5088 trong trinh duyet ngoai; Ctrl+C de dung.'
    # The app treats its working directory as a protected repository directory.
    # Use the script directory, never an arbitrary caller cwd such as TEMP.
    Push-Location -LiteralPath $PSScriptRoot
    $locationPushed = $true
    # Discard child output, including startup failures: never echo configuration or upstream errors.
    & $Dotnet $WebDll *> $null
    if ($LASTEXITCODE -ne 0) { throw 'host failed' }
}
catch {
    Write-Host 'Khong khoi dong duoc. Kiem tra duong dan DLL/kho, dotnet, chung chi HTTPS va cong 5088. Kho va khoa khong duoc tao lai boi launcher.'
    exit 1
}
finally {
    if ($locationPushed) { Pop-Location }
    if ($pointer -ne [IntPtr]::Zero) { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer) }
    if ($null -ne $id) { $id.Dispose() }
    if ($null -ne $secret) { $secret.Dispose() }
    foreach ($name in $names) { [Environment]::SetEnvironmentVariable($name, $previous[$name], 'Process') }
}
