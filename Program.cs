using Microsoft.EntityFrameworkCore;
using cars_rental.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. إضافة الـ Controllers
builder.Services.AddControllers();

// 2. تفعيل الـ Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. إضافة الـ CORS
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", b =>
        b.AllowAnyHeader()
         .AllowAnyMethod()
         .AllowAnyOrigin());
});

// 4. قاعدة البيانات
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<CarRentalDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build(); // تعريف الـ app مرة واحدة فقط هنا

// 5. تشغيل الـ Swagger UI في بيئة التطوير
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// --- الترتيب هنا مهم جداً للملفات والـ CORS ---

app.UseStaticFiles(); // 1. السماح بقراءة ملفات الـ wwwroot

app.UseRouting();    // 2. تفعيل التوجيه

app.UseCors("AllowAll"); // 3. تفعيل الـ CORS

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers(); // 4. ربط الـ API Controllers

app.Run();