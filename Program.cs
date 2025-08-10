using EmployeeManagement.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MySql.EntityFrameworkCore.Extensions;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();  
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".EmployeeManagement.Session";
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Set session timeout
    options.Cookie.IsEssential = true; 
});


var connectionString = builder.Configuration.GetConnectionString("MySqlCon");
//builder.Services.AddDbContext<EmployeeMgtContext>(options =>
//{
//    options.UseMySQL(builder.Configuration.GetConnectionString("MySqlCon"));
//});

builder.Services.AddDbContext<EmployeeMgtContext>(options =>
{
    options.UseMySQL(connectionString); // Pass the connection string
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseSession();
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
     //pattern: "{controller=Employee}/{action=Create}/{id?}");
     pattern: "{controller=Login}/{action=Login}/{id?}");
app.Run();
