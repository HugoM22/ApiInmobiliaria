using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(o => {
    o.TokenValidationParameters = new TokenValidationParameters {
      ValidateIssuer = false, ValidateAudience = false,
      ValidateIssuerSigningKey = true,
      IssuerSigningKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
  });

builder.Services.AddAuthorization();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
  .AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));

builder.Services.AddControllers();

var app = builder.Build();
app.UseCors();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

/* seed minimo (dev)
using (var scope = app.Services.CreateScope()){
  var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
  if (!db.Propietarios.Any()){
    db.Propietarios.Add(new Inmobiliaria.Api.Models.Propietario{
      Nombre="Hugo", Apellido="Muñoz", Dni="43551960",
      Telefono="2664466565", Email="munozhugo46@gmail.com",
      PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456")
    });
    db.SaveChanges();
  }
}
*/

app.Run();
