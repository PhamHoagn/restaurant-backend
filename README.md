# Hoang's Bistro – Backend

Logic bán món C# chạy offline. Lớp `Sales` lưu số phần và doanh thu trong phiên chơi. Chương trình console cho phép thử logic độc lập với Unity.

## Chạy trên máy

Cài .NET SDK 10, sau đó chạy:

```bash
git clone https://github.com/PhamHoagn/restaurant-backend.git
cd restaurant-backend
dotnet run
```

Nhập `25` rồi nhấn Enter hai lần, mỗi lần nhập một giá. Kết quả sau hai lượt là 2 phần và 50 xu. Nhập `q` để thoát.

[Frontend Unity](https://github.com/PhamHoagn/restaurant-frontend) sử dụng bản sao `Sales.cs` trong `Assets`. Khi thay đổi logic, cập nhật file này ở cả hai repo.
