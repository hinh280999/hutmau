# Script tạo installer đơn giản cho WorkTimeCalculator
# Tạo file ZIP và script cài đặt tự động

param(
    [string]$OutputDir = "Installer"
)

Write-Host "Đang tạo installer đơn giản..." -ForegroundColor Green

# Tạo thư mục output
if (Test-Path $OutputDir) {
    Remove-Item $OutputDir -Recurse -Force
}
New-Item -ItemType Directory -Path $OutputDir | Out-Null

# Đảm bảo đã publish
if (-not (Test-Path "publish\WorkTimeCalculator.exe")) {
    Write-Host "Đang publish ứng dụng..." -ForegroundColor Yellow
    dotnet publish WorkTimeCalculator.csproj -c Release -p:PublishSingleFile=true -p:SelfContained=true -p:RuntimeIdentifier=win-x64 --output "publish"
}

# Tạo thư mục trong installer
$appDir = Join-Path $OutputDir "WorkTimeCalculator"
New-Item -ItemType Directory -Path $appDir | Out-Null

# Copy files
Write-Host "Đang copy files..." -ForegroundColor Yellow
Copy-Item "publish\*" -Destination $appDir -Recurse -Force

# Tạo script cài đặt
$installScript = @"
@echo off
echo ========================================
echo    MAY TINH GIO LAM VIEC
echo    Cai dat ung dung
echo ========================================
echo.

set "INSTALL_DIR=%ProgramFiles%\WorkTimeCalculator"
set "SHORTCUT_DIR=%APPDATA%\Microsoft\Windows\Start Menu\Programs\WorkTimeCalculator"

echo Dang cai dat vao: %INSTALL_DIR%
echo.

REM Tạo thư mục cài đặt
if not exist "%INSTALL_DIR%" mkdir "%INSTALL_DIR%"

REM Copy files
echo Dang copy files...
xcopy /E /I /Y "%~dp0WorkTimeCalculator\*" "%INSTALL_DIR%\"

REM Tạo shortcut trên desktop
echo Dang tao shortcut...
set "DESKTOP=%USERPROFILE%\Desktop"
set "SHORTCUT=%DESKTOP%\May Tinh Gio Lam Viec.lnk"

powershell -Command "$WshShell = New-Object -ComObject WScript.Shell; `$Shortcut = $WshShell.CreateShortcut('%SHORTCUT%'); `$Shortcut.TargetPath = '%INSTALL_DIR%\WorkTimeCalculator.exe'; `$Shortcut.WorkingDirectory = '%INSTALL_DIR%'; `$Shortcut.Save()"

REM Tạo shortcut trong Start Menu
if not exist "%SHORTCUT_DIR%" mkdir "%SHORTCUT_DIR%"
set "START_MENU_SHORTCUT=%SHORTCUT_DIR%\May Tinh Gio Lam Viec.lnk"
powershell -Command "$WshShell = New-Object -ComObject WScript.Shell; `$Shortcut = $WshShell.CreateShortcut('%START_MENU_SHORTCUT%'); `$Shortcut.TargetPath = '%INSTALL_DIR%\WorkTimeCalculator.exe'; `$Shortcut.WorkingDirectory = '%INSTALL_DIR%'; `$Shortcut.Save()"

REM Thêm vào PATH (tùy chọn)
REM setx PATH "%PATH%;%INSTALL_DIR%" /M

echo.
echo ========================================
echo    Cai dat thanh cong!
echo ========================================
echo.
echo Ung dung da duoc cai dat vao: %INSTALL_DIR%
echo.
pause

REM Mở ứng dụng
start "" "%INSTALL_DIR%\WorkTimeCalculator.exe"
"@

$installScript | Out-File -FilePath (Join-Path $OutputDir "CaiDat.bat") -Encoding UTF8

# Tạo script gỡ cài đặt
$uninstallScript = @"
@echo off
echo ========================================
echo    MAY TINH GIO LAM VIEC
echo    Go cai dat ung dung
echo ========================================
echo.

set "INSTALL_DIR=%ProgramFiles%\WorkTimeCalculator"
set "SHORTCUT_DIR=%APPDATA%\Microsoft\Windows\Start Menu\Programs\WorkTimeCalculator"
set "DESKTOP=%USERPROFILE%\Desktop"

echo Dang go cai dat...
echo.

REM Xóa shortcuts
if exist "%DESKTOP%\May Tinh Gio Lam Viec.lnk" del "%DESKTOP%\May Tinh Gio Lam Viec.lnk"
if exist "%SHORTCUT_DIR%\May Tinh Gio Lam Viec.lnk" del "%SHORTCUT_DIR%\May Tinh Gio Lam Viec.lnk"
if exist "%SHORTCUT_DIR%" rmdir "%SHORTCUT_DIR%"

REM Xóa thư mục cài đặt
if exist "%INSTALL_DIR%" (
    echo Dang xoa thu muc: %INSTALL_DIR%
    rmdir /S /Q "%INSTALL_DIR%"
)

echo.
echo ========================================
echo    Go cai dat thanh cong!
echo ========================================
echo.
pause
"@

$uninstallScript | Out-File -FilePath (Join-Path $OutputDir "GoCaiDat.bat") -Encoding UTF8

# Tạo file README
$readme = @"
MÁY TÍNH GIỜ LÀM VIỆC - HƯỚNG DẪN CÀI ĐẶT
==========================================

CÁCH CÀI ĐẶT:
1. Chạy file "CaiDat.bat" bằng quyền Administrator
2. Làm theo hướng dẫn trên màn hình
3. Ứng dụng sẽ được cài đặt vào: C:\Program Files\WorkTimeCalculator
4. Shortcut sẽ được tạo trên Desktop và Start Menu

CÁCH GỠ CÀI ĐẶT:
1. Chạy file "GoCaiDat.bat" bằng quyền Administrator
2. Hoặc xóa thủ công thư mục: C:\Program Files\WorkTimeCalculator

YÊU CẦU HỆ THỐNG:
- Windows 10/11 (64-bit)
- .NET 8.0 Runtime (đã được bundle trong ứng dụng)

LƯU Ý:
- Cần quyền Administrator để cài đặt vào Program Files
- Dữ liệu lịch sử được lưu trong: %APPDATA%\WorkTimeCalculator
"@

$readme | Out-File -FilePath (Join-Path $OutputDir "HUONG_DAN.txt") -Encoding UTF8

Write-Host "`nĐã tạo installer thành công!" -ForegroundColor Green
Write-Host "Thư mục installer: $OutputDir" -ForegroundColor Cyan
Write-Host "`nCác file trong installer:" -ForegroundColor Yellow
Write-Host "  - WorkTimeCalculator\ (thư mục chứa ứng dụng)"
Write-Host "  - CaiDat.bat (script cài đặt)"
Write-Host "  - GoCaiDat.bat (script gỡ cài đặt)"
Write-Host "  - HUONG_DAN.txt (hướng dẫn)"
Write-Host "`nCách sử dụng:" -ForegroundColor Yellow
Write-Host "  1. Nén thư mục '$OutputDir' thành file ZIP"
Write-Host "  2. Gửi file ZIP cho người dùng"
Write-Host "  3. Người dùng giải nén và chạy 'CaiDat.bat' bằng quyền Administrator" -ForegroundColor Cyan

