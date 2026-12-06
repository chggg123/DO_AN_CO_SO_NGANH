
using System.IO;
using Microsoft.Extensions.FileProviders;
var builder = WebApplication.CreateBuilder(args);
// Đăng ký bộ điều khiển để tiếp nhận các API
builder.Services.AddControllers();
var app = builder.Build();
// Lấy đường dẫn đến thư mục giao diện
string duongDanGiaoDien = Path.Combine(
    app.Environment.ContentRootPath,
    "Interface_Calculator"
);
// Tạo bộ cung cấp tệp để đọc HTML, CSS và JavaScript
var giaoDien = new PhysicalFileProvider(
    duongDanGiaoDien
);
// Cấu hình trang mặc định là index.html
app.UseDefaultFiles(new DefaultFilesOptions
{
    FileProvider = giaoDien,
    DefaultFileNames = { "index.html" }
});
// Cho phép trình duyệt truy cập các tệp tĩnh
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = giaoDien
});
// Kích hoạt các bộ điều khiển API
app.MapControllers();
// Khởi động ứng dụng
string cong = Environment.GetEnvironmentVariable("PORT");
if (string.IsNullOrWhiteSpace(cong))
{
    app.Run();
}
else
{
    if (!int.TryParse(cong, out int soCong) ||
        soCong < 1 ||
        soCong > 65535)
    {
        throw new InvalidOperationException("Biến PORT không hợp lệ.");
    }
    // Lắng nghe cổng do Vercel cấp trong môi trường container
    app.Run("http://0.0.0.0:" + soCong);
}
