var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Разрешает искать index.html при обращении к корню сайта "/"
app.UseDefaultFiles();

// Разрешает отдавать статические файлы (HTML, CSS, JS) из папки wwwroot
app.UseStaticFiles();

app.Run();