# Loại đầu vào: threat model, asset/data inventory, trust boundary, mapping quyền, key/storage/retention/deletion, bên thứ ba, baseline, ASVS applicability matrix, gap register, guard synthetic/local

[CmdletBinding()]
param(
    [string] $Root = (Join-Path $PSScriptRoot '..' '..')
)

$ErrorActionPreference = 'Stop'

function Read-PublicArtifact([string] $Name) {
    $path = Join-Path $Root (Join-Path 'docs/security' $Name)
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
        throw "Thiếu đầu ra công khai được yêu cầu: docs/security/$Name"
    }

    return Get-Content -LiteralPath $path -Raw -Encoding UTF8
}

function Assert-ContainsAny([string] $Text, [string[]] $Patterns, [string] $CaseName) {
    foreach ($pattern in $Patterns) {
        if ($Text -match $pattern) {
            return
        }
    }

    throw "[$CaseName] Không tìm thấy nội dung đối chiếu cho: $($Patterns -join ', ')"
}

function Invoke-Subtest([string] $Name, [scriptblock] $Body) {
    try {
        & $Body
        Write-Output "PASS: $Name"
    }
    catch {
        Write-Output "FAIL: $Name — $($_.Exception.Message)"
        $script:Failed = $true
    }
}

$baseline = $null
$matrix = $null
$gaps = $null
$Failed = $false

Invoke-Subtest 'Threat model — rủi ro và giới hạn quan sát được' {
    $script:baseline = Read-PublicArtifact 'release-baseline.md'
    Assert-ContainsAny $baseline @('threat model', 'mô hình đe dọa', 'đe dọa') 'Threat model'
}

Invoke-Subtest 'Asset/data inventory — tài sản và dữ liệu' {
    if ($null -eq $baseline) { $script:baseline = Read-PublicArtifact 'release-baseline.md' }
    Assert-ContainsAny $baseline @('asset', 'tài sản') 'Asset/data inventory'
    Assert-ContainsAny $baseline @('data', 'dữ liệu') 'Asset/data inventory'
}

Invoke-Subtest 'Trust boundary — ranh giới tin cậy' {
    if ($null -eq $baseline) { $script:baseline = Read-PublicArtifact 'release-baseline.md' }
    Assert-ContainsAny $baseline @('trust boundary', 'ranh giới tin cậy') 'Trust boundary'
}

Invoke-Subtest 'Mapping quyền — actor và quyền' {
    if ($null -eq $baseline) { $script:baseline = Read-PublicArtifact 'release-baseline.md' }
    Assert-ContainsAny $baseline @('actor', 'tác nhân', 'vai trò') 'Mapping quyền'
    Assert-ContainsAny $baseline @('quyền', 'permission', 'authorization', 'ủy quyền') 'Mapping quyền'
}

Invoke-Subtest 'Key/storage/retention/deletion — khóa, lưu trữ, giữ và xóa' {
    if ($null -eq $baseline) { $script:baseline = Read-PublicArtifact 'release-baseline.md' }
    Assert-ContainsAny $baseline @('key', 'khóa') 'Key/storage/retention/deletion'
    Assert-ContainsAny $baseline @('storage', 'lưu trữ', 'kho') 'Key/storage/retention/deletion'
    Assert-ContainsAny $baseline @('retention', 'lưu giữ', 'thời gian giữ') 'Key/storage/retention/deletion'
    Assert-ContainsAny $baseline @('deletion', 'xóa') 'Key/storage/retention/deletion'
}

Invoke-Subtest 'Bên thứ ba — phụ thuộc và nơi nhận dữ liệu' {
    if ($null -eq $baseline) { $script:baseline = Read-PublicArtifact 'release-baseline.md' }
    Assert-ContainsAny $baseline @('bên thứ ba', 'third[- ]party', 'nhà cung cấp', 'provider') 'Bên thứ ba'
}

Invoke-Subtest 'Baseline — route, actor, boundary và control' {
    if ($null -eq $baseline) { $script:baseline = Read-PublicArtifact 'release-baseline.md' }
    Assert-ContainsAny $baseline @('route', 'đường vào', 'endpoint') 'Baseline'
    Assert-ContainsAny $baseline @('control', 'kiểm soát') 'Baseline'
    Assert-ContainsAny $baseline @('giới hạn', 'limitation', 'scope') 'Baseline'
}

Invoke-Subtest 'ASVS applicability matrix — Level 2 và cách kiểm' {
    $script:matrix = Read-PublicArtifact 'asvs-l2-matrix.md'
    Assert-ContainsAny $matrix @('ASVS 5\.0\.0', '5\.0\.0') 'ASVS applicability matrix'
    Assert-ContainsAny $matrix @('Level 2', 'L2', 'Mức 2') 'ASVS applicability matrix'
    Assert-ContainsAny $matrix @('applicability', 'áp dụng', 'phạm vi') 'ASVS applicability matrix'
    Assert-ContainsAny $matrix @('cách kiểm', 'verification', 'kiểm tra') 'ASVS applicability matrix'
    Assert-ContainsAny $matrix @('bằng chứng', 'evidence', 'không áp dụng', 'not applicable') 'ASVS applicability matrix'
}

Invoke-Subtest 'Gap register — severity, child ticket, dependency, owner, status' {
    $script:gaps = Read-PublicArtifact 'gap-register.md'
    foreach ($field in @(
        @('severity', 'mức độ', 'độ nghiêm trọng'),
        @('child ticket', 'ticket con', 'vé con'),
        @('dependency', 'phụ thuộc'),
        @('owner', 'chủ sở hữu', 'người phụ trách'),
        @('status', 'trạng thái')
    )) {
        Assert-ContainsAny $gaps $field 'Gap register'
    }

    if ($gaps -match '(?i)(no gaps|không có gap|không còn gap)') {
        throw '[Gap register] Báo cáo phủ nhận toàn bộ gap thay vì giữ gap và trạng thái của chúng.'
    }
}

Invoke-Subtest 'Guard synthetic/local — phạm vi dữ liệu và triển khai' {
    if ($null -eq $baseline) { $script:baseline = Read-PublicArtifact 'release-baseline.md' }
    $combined = $baseline + "`n" + $matrix + "`n" + $gaps
    Assert-ContainsAny $combined @('synthetic', 'dữ liệu giả', 'dữ liệu thử') 'Guard synthetic/local'
    Assert-ContainsAny $combined @('local', 'loopback', 'cục bộ') 'Guard synthetic/local'
}

if ($Failed) {
    exit 1
}
