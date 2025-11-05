# HƯỚNG DẪN CÀI ĐẶT PHẦN MỀM
## Máy Tính Giờ Làm Việc

---

## CÁCH 1: SỬ DỤNG FILE INSTALLER (KHUYẾN NGHỊ)

### Bước 1: Chuẩn bị
- Copy toàn bộ thư mục `Installer` hoặc file ZIP đã nén sang máy khác
- Hoặc copy file `publish\WorkTimeCalculator.exe` (nếu muốn portable)

### Bước 2: Cài đặt
1. **Giải nén** file ZIP (nếu có)
2. **Chạy file `CaiDat.bat`** bằng **quyền Administrator**:
   - Click chuột phải vào file `CaiDat.bat`
   - Chọn "Run as administrator"
3. Làm theo hướng dẫn trên màn hình
4. Ứng dụng sẽ được cài đặt vào: `C:\Program Files\WorkTimeCalculator`
5. Shortcut sẽ được tạo trên Desktop và Start Menu

### Bước 3: Sử dụng
- Double-click vào shortcut trên Desktop
- Hoặc tìm trong Start Menu: "Máy Tính Giờ Làm Việc"

### Gỡ cài đặt
- Chạy file `GoCaiDat.bat` bằng quyền Administrator
- Hoặc xóa thủ công thư mục: `C:\Program Files\WorkTimeCalculator`

---

## CÁCH 2: SỬ DỤNG FILE PORTABLE (KHÔNG CẦN CÀI ĐẶT)

### Bước 1: Copy file
- Copy file `publish\WorkTimeCalculator.exe` sang máy khác
- Có thể đặt ở bất kỳ đâu (Desktop, USB, v.v.)

### Bước 2: Chạy trực tiếp
- Double-click vào file `WorkTimeCalculator.exe`
- Không cần cài đặt, chạy ngay được

### Lưu ý:
- Dữ liệu lịch sử sẽ được lưu tại: `%APPDATA%\WorkTimeCalculator`
- File portable có thể chạy từ USB hoặc bất kỳ thư mục nào

---

## YÊU CẦU HỆ THỐNG

### Tối thiểu:
- **Windows 10/11** (64-bit)
- **.NET 8.0 Runtime** (đã được bundle trong file .exe nếu dùng single-file)

### Kiểm tra .NET Runtime:
- Nếu chạy file portable và gặp lỗi, cần cài .NET 8.0 Runtime:
  - Tải từ: https://dotnet.microsoft.com/download/dotnet/8.0
  - Chọn "Desktop Runtime" cho Windows x64

---

## VỊ TRÍ LƯU DỮ LIỆU

Dữ liệu của ứng dụng (lịch sử, settings) được lưu tại:
```
%APPDATA%\WorkTimeCalculator\
```
- Windows path: `C:\Users\[Tên_User]\AppData\Roaming\WorkTimeCalculator\`

---

## TROUBLESHOOTING

### Lỗi: "Windows protected your PC"
1. Click "More info"
2. Click "Run anyway"
3. Hoặc thêm vào Windows Defender Exclusion

### Lỗi: "Application requires .NET Runtime"
- Cài đặt .NET 8.0 Desktop Runtime từ Microsoft

### Lỗi: "Access Denied" khi cài đặt
- Đảm bảo chạy `CaiDat.bat` bằng quyền Administrator
- Click chuột phải → "Run as administrator"

---

## TÓM TẮT NHANH

### Cài đặt đầy đủ:
```
1. Copy thư mục "Installer" sang máy khác
2. Chạy "CaiDat.bat" (Run as administrator)
3. Xong!
```

### Portable (không cần cài):
```
1. Copy file "WorkTimeCalculator.exe" sang máy khác
2. Double-click để chạy
3. Xong!
```

---

## LIÊN HỆ HỖ TRỢ

Nếu gặp vấn đề, kiểm tra:
- Windows version (phải Windows 10/11)
- Quyền Administrator
- .NET Runtime đã cài đặt chưa

