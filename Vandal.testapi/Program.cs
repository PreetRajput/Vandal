using Microsoft.EntityFrameworkCore;
using Vandal.SDK;
using Vandal.SDK.Interfaces;
using Vandal.SDK.Services;
using Vandal.testapi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<RequestTrace>();
builder.Services.AddScoped<VandalQueryInterceptor>();
builder.Services.AddSingleton<IRequestExecutionStore, JsonRequestExecutionStore>();
builder.Services.AddDbContext<VandalDBContext>((sp, options) =>
{
    options.UseSqlite("Data Source=vandal.db");
    options.AddInterceptors(sp.GetRequiredService<VandalQueryInterceptor>());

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
