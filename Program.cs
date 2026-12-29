using HoangsBistro;

var sales = new Sales();
Console.WriteLine("Nhập giá món theo xu, nhấn Enter để bán. Nhập q để thoát.");
while (Console.ReadLine() is string input && input != "q")
{
    if (!int.TryParse(input, out int price) || price <= 0 || price > int.MaxValue - sales.Revenue)
    {
        Console.WriteLine("Giá không hợp lệ.");
        continue;
    }

    sales.Sell(price);
    Console.WriteLine($"Đã bán {sales.Sold} phần. Doanh thu: {sales.Revenue} xu.");
}
