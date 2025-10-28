using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using FAQdeta.Data;

/*1. サービスの登録（DIコンテナ）
2.アプリケーションのビルド
3.ミドルウェアの構成（リクエスト処理パイプライン）
4. ルーティングの設定
5. アプリの起動*/

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<FAQdetaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("FAQdetaContext") ?? throw new InvalidOperationException("Connection string 'FAQdetaContext' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
