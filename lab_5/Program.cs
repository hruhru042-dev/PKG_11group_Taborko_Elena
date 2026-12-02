var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles(); // автоматически ищет index.html при заходе на "/"
app.UseStaticFiles();  // разрешает отдавать файлы из wwwroot

app.Run();