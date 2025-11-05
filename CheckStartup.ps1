# Script kiểm tra xem WorkTimeCalculator có trong Windows Startup không

$AppName = "WorkTimeCalculator"
$RegistryPath = "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Run"

Write-Host "=== Kiểm tra Windows Startup ===" -ForegroundColor Cyan
Write-Host ""

$value = Get-ItemProperty -Path $RegistryPath -Name $AppName -ErrorAction SilentlyContinue

if ($value -and $value.$AppName)
{
    Write-Host "✓ $AppName ĐÃ ĐƯỢC THÊM vào Windows Startup" -ForegroundColor Green
    Write-Host ""
    Write-Host "Thông tin:" -ForegroundColor Yellow
    Write-Host "  Tên: $AppName" -ForegroundColor White
    Write-Host "  Đường dẫn: $($value.$AppName)" -ForegroundColor White
    Write-Host ""
    Write-Host "Để kiểm tra trong Task Manager:" -ForegroundColor Cyan
    Write-Host "  1. Nhấn Ctrl + Shift + Esc để mở Task Manager" -ForegroundColor White
    Write-Host "  2. Chuyển sang tab 'Startup'" -ForegroundColor White
    Write-Host "  3. Tìm 'WorkTimeCalculator' trong danh sách" -ForegroundColor White
}
else
{
    Write-Host "✗ $AppName CHƯA ĐƯỢC THÊM vào Windows Startup" -ForegroundColor Red
    Write-Host ""
    Write-Host "Để thêm vào Startup:" -ForegroundColor Yellow
    Write-Host "  1. Mở ứng dụng WorkTimeCalculator" -ForegroundColor White
    Write-Host "  2. Nhấn nút 'Cài đặt'" -ForegroundColor White
    Write-Host "  3. Tích vào 'Tự động khởi động ứng dụng cùng Windows'" -ForegroundColor White
    Write-Host "  4. Nhấn SAVE" -ForegroundColor White
}

Write-Host ""
