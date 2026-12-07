param(
    [Parameter(Mandatory = $true)][string]$SyntheticStore,
    [Parameter(Mandatory = $true)][string]$WebDll,
    [string]$Dotnet = 'dotnet',
    [switch]$EnablePasskeys,
    [string]$PasskeyOrigin = 'https://localhost:5088'
)

$ErrorActionPreference = 'Stop'
$names = @('DOTNET_ENVIRONMENT', 'ASPNETCORE_ENVIRONMENT', 'SyntheticDemo', 'SyntheticAccounts',
    'SyntheticStore', 'Authentication__Google__Enabled', 'Authentication__Google__ClientId',
    'Authentication__Google__ClientSecret', 'Authentication__Passkey__Enabled', 'Authentication__Passkey__Origin')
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
    if ($EnablePasskeys -and $PasskeyOrigin -cnotmatch '^https://localhost:[0-9]{1,5}$') {
        throw 'invalid passkey origin'
    }
    if ($EnablePasskeys) {
        $originUri = $null
        if (-not [Uri]::TryCreate($PasskeyOrigin, [UriKind]::Absolute, [ref]$originUri) -or $originUri.Port -lt 1) {
            throw 'invalid passkey origin'
        }
        $env:Authentication__Passkey__Enabled = 'true'
        $env:Authentication__Passkey__Origin = $PasskeyOrigin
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
    $displayOrigin = if ($EnablePasskeys) { $PasskeyOrigin } else { 'https://localhost:5088' }
    Write-Host "Dang khoi dong. Mo $displayOrigin trong trinh duyet ngoai; Ctrl+C de dung."
    # A Debug build does not necessarily copy wwwroot. Select the project
    # belonging to this DLL, not the caller's cwd or an unrelated checkout.
    $workingDirectory = $PSScriptRoot
    $dllDirectory = [IO.DirectoryInfo]::new([IO.Path]::GetDirectoryName($WebDll))
    $debugDirectory = $dllDirectory.Parent
    $binDirectory = if ($null -ne $debugDirectory) { $debugDirectory.Parent } else { $null }
    $projectDirectory = if ($null -ne $binDirectory) { $binDirectory.Parent } else { $null }
    if ($null -ne $projectDirectory -and $debugDirectory.Name -eq 'Debug' -and
        $binDirectory.Name -eq 'bin' -and
        (Test-Path -LiteralPath (Join-Path $projectDirectory.FullName 'TaxManager.Web.csproj') -PathType Leaf) -and
        (Test-Path -LiteralPath (Join-Path $projectDirectory.FullName 'wwwroot') -PathType Container)) {
        $workingDirectory = $projectDirectory.FullName
    }
    # The app protects this directory from containing its key. Never use an
    # arbitrary caller cwd (in particular TEMP) as the protected directory.
    Push-Location -LiteralPath $workingDirectory
    $locationPushed = $true
    # Discard child output, including startup failures: never echo configuration or upstream errors.
    & $Dotnet $WebDll *> $null
    if ($LASTEXITCODE -ne 0) { throw 'host failed' }
}
catch {
    Write-Host 'Khong khoi dong duoc. Kiem tra duong dan DLL/kho, dotnet, chung chi HTTPS, cong va PasskeyOrigin (HTTPS localhost:port). Kho va khoa khong duoc tao lai boi launcher.'
    exit 1
}
finally {
    if ($locationPushed) { Pop-Location }
    if ($pointer -ne [IntPtr]::Zero) { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer) }
    if ($null -ne $id) { $id.Dispose() }
    if ($null -ne $secret) { $secret.Dispose() }
    foreach ($name in $names) { [Environment]::SetEnvironmentVariable($name, $previous[$name], 'Process') }
}
