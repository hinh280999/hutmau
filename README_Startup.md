# Hướng dẫn thêm ứng dụng vào Windows Startup

## Cách 1: Sử dụng tính năng trong ứng dụng (Dễ nhất)

1. Mở ứng dụng **WorkTimeCalculator**
2. Nhấn nút **Cài đặt** (biểu tượng bánh răng)
3. Tích vào checkbox **"Tự động khởi động ứng dụng cùng Windows"**
4. Nhấn **SAVE**
5. Ứng dụng sẽ tự động được thêm vào Windows Startup

## Cách 2: Sử dụng Script PowerShell

### Thêm vào Startup:
1. Mở PowerShell với quyền Administrator
2. Chuyển đến thư mục project:
   ```powershell
   cd "C:\Users\hinhpt\Desktop\WorkTimeCalculator_VN_ModernUI"
   ```
3. Chạy script:
   ```powershell
   .\AddToStartup.ps1
   ```

### Xóa khỏi Startup:
```powershell
.\AddToStartup.ps1 -Remove
```

## Cách 3: Thủ công (Registry)

1. Nhấn `Win + R` để mở Run
2. Gõ `regedit` và nhấn Enter
3. Điều hướng đến: `HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Run`
4. Tạo String Value mới với tên: `WorkTimeCalculator`
5. Đặt giá trị là đường dẫn đầy đủ đến file `.exe` (ví dụ: `"C:\Users\hinhpt\Desktop\WorkTimeCalculator_VN_ModernUI\bin\Debug\net8.0-windows\WorkTimeCalculator.exe"`)

## Lưu ý:

- **Tự động điền thời gian**: Khi bật tính năng này, ứng dụng sẽ tự động điền thời gian hiện tại (thời gian mở máy) vào ô Start Time khi khởi động.
- **Tự động khởi động**: Ứng dụng sẽ tự động mở khi bạn đăng nhập vào Windows.
- Để tắt tính năng tự động khởi động, bỏ tích checkbox trong Settings hoặc chạy script với tham số `-Remove`.

## Kiểm tra trạng thái:

Bạn có thể kiểm tra ứng dụng có trong Startup chưa bằng cách:
1. Mở Task Manager (`Ctrl + Shift + Esc`)
2. Chuyển sang tab **Startup**
3. Tìm **WorkTimeCalculator** trong danh sách




