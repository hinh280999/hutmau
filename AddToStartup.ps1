# Script PowerShell để thêm WorkTimeCalculator vào Windows Startup
# Chạy script này với quyền Administrator

param(
    [switch]$Remove
)

$AppName = "WorkTimeCalculator"
$RegistryPath = "HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Run"

# Lấy đường dẫn thư mục hiện tại
$CurrentPath = Split-Path -Parent $MyInvocation.MyCommand.Path
$ExePath = Join-Path $CurrentPath "bin\Debug\net8.0-windows\WorkTimeCalculator.exe"

# Kiểm tra file exe có tồn tại không
if (-not (Test-Path $ExePath))
{
    Write-Host "Không tìm thấy file WorkTimeCalculator.exe tại: $ExePath" -ForegroundColor Red
    Write-Host "Vui lòng build project trước khi chạy script này." -ForegroundColor Yellow
    exit 1
}

if ($Remove)
{
    # Xóa khỏi Startup
    try
    {
        Remove-ItemProperty -Path $RegistryPath -Name $AppName -ErrorAction SilentlyContinue
        Write-Host "Đã xóa $AppName khỏi Windows Startup." -ForegroundColor Green
    }
    catch
    {
        Write-Host "Không thể xóa khỏi Startup: $_" -ForegroundColor Red
    }
}
else
{
    # Thêm vào Startup
    try
    {
        $ExePathWithQuotes = "`"$ExePath`""
        Set-ItemProperty -Path $RegistryPath -Name $AppName -Value $ExePathWithQuotes
        Write-Host "Đã thêm $AppName vào Windows Startup." -ForegroundColor Green
        Write-Host "Đường dẫn: $ExePathWithQuotes" -ForegroundColor Cyan
    }
    catch
    {
        Write-Host "Không thể thêm vào Startup: $_" -ForegroundColor Red
        Write-Host "Vui lòng chạy PowerShell với quyền Administrator." -ForegroundColor Yellow
    }
}

# Hiển thị trạng thái hiện tại
Write-Host "`nTrạng thái hiện tại:" -ForegroundColor Yellow
$CurrentValue = Get-ItemProperty -Path $RegistryPath -Name $AppName -ErrorAction SilentlyContinue
if ($CurrentValue)
{
    Write-Host "✓ $AppName đã được thêm vào Startup" -ForegroundColor Green
    Write-Host "  Giá trị: $($CurrentValue.$AppName)" -ForegroundColor Cyan
}
else
{
    Write-Host "✗ $AppName chưa được thêm vào Startup" -ForegroundColor Red
}




