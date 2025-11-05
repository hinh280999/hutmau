# Script tạo installer bằng Inno Setup
# Yêu cầu: Cài đặt Inno Setup từ https://jrsoftware.org/isdl.php

$publishPath = "publish"
$innoScriptPath = "installer-script.iss"
$innoCompilerPath = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"

# Kiểm tra xem đã publish chưa
if (-not (Test-Path $publishPath)) {
    Write-Host "Chưa có thư mục publish. Đang publish..."
    dotnet publish WorkTimeCalculator.csproj -c Release -p:PublishSingleFile=true -p:SelfContained=true -p:RuntimeIdentifier=win-x64 --output $publishPath
}

# Kiểm tra Inno Setup
if (-not (Test-Path $innoCompilerPath)) {
    Write-Host "Inno Setup chưa được cài đặt. Đang tạo script thủ công..."
    Write-Host "Vui lòng cài đặt Inno Setup từ: https://jrsoftware.org/isdl.php"
    Write-Host "Sau đó chạy lại script này hoặc build file installer-script.iss bằng Inno Setup Compiler"
    exit 1
}

# Build installer
Write-Host "Đang tạo installer..."
& $innoCompilerPath $innoScriptPath

if ($LASTEXITCODE -eq 0) {
    Write-Host "Tạo installer thành công!"
    Write-Host "File installer nằm trong thư mục: Output"
} else {
    Write-Host "Lỗi khi tạo installer!"
}

