using Laboratory1;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// сервисы аутентификации и авторизации
builder.Services.AddControllers();
builder.Services.
    AddAuthentication(JwtBearerDefaults.AuthenticationScheme).
    AddJwtBearer(JwtService.ConfigureJwtOptions);
builder.Services.AddAuthorization();
builder.Services.AddSingleton<JwtService>();


var app = builder.Build();

app.MapControllers();

// добавить middleware аутентификации и авторизации
app.UseAuthentication();
app.UseAuthorization();


app.Run();
