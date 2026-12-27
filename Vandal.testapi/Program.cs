using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Vandal.testapi;
using Vandal.testapi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<VandalDBContext>(options =>
{
    options.UseSqlite("Data Source=vandal.db");
    options.AddInterceptors(new VandalQueryInterceptor());
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.UseHttpsRedirection();
app.UseMiddleware<VandalMiddleware>();

app.Run();
