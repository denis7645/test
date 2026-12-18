using Fitness_Gym.Data;
using Microsoft.EntityFrameworkCore;
using System.IO;


var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "static" // Указываем папку прямо при создании билдера
}); 
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Регистрация сервисов
builder.Services.AddControllers()
.AddJsonOptions(options =>
 {
     // Указываем сериализатору игнорировать циклические ссылки
     options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
 });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    Directory.CreateDirectory("Data");
    dbContext.Database.Migrate();
}
// 3. Настройка конвейера обработки запросов
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthorization(); // <--- Проверка прав
app.MapControllers();   // <--- Маршрутизация к контроллерам


app.Run();
