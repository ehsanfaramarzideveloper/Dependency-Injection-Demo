using DependencyInjectionSample.DI;



var builder = WebApplication.CreateBuilder(args);
/*
 * برای حل مشکلات چسبندگی و رفع مشکلات در زمان توسعه توصیه میشه از 
 * Dependency Injection استفاده بشه
 */
builder.Services.AddSingleton<IFirstSingleTone, FirstSingleTone>();//حالا از این به بعد هر جایی که دوست داشته باشم این سینگل تون رو اینجکت میکنم 
builder.Services.AddSingleton<ISecondSingleTone, SecondSingleTone>();//ما زنجیره رو گفتیم اینه حالا پیاده سازی با خودته 
builder.Services.AddSingleton<ConceatSingleTone, ConceatSingleTone>();//Concreat Injection 
builder.Services.AddTransient<IThreeTransient, ThreeTransient>();//transient
builder.Services.AddScoped<IFourScope, FourScope>();//Scope



var app = builder.Build();

//Middleware بسازیم از کلاس FirstSingleTone
//app.MapGet("/first", async (HttpContext context, IFirstSingleTone first) =>
//{
//    await context.Response.WriteAsync(first.GetGuid());
//});

//Transiant
app.MapGet("/first", async (HttpContext context, IFirstSingleTone first01, IFirstSingleTone first02) =>
{
    await context.Response.WriteAsync($"{first01.GetGuid()}----------{first02.GetGuid}");
});

//app.MapGet("/three", async{HttpContent content,IThreeTransient three01,IThreeTransient three02)=>
//{
//    await context.Response.WriteAsync ($"{three01.GetGuid()}********{three02.GetGuid()}");
//});

//Scope
//app.MapGet("/four",async(HttpContent context,IFourScope four01,IFourScope four02) =>
//{
//    await context.Response.WriteAsync($"{four01.GetGuid()}#########{four02.GetGuid()}");
//});



app.MapGet("/conc", async (HttpContext contex, ConceatSingleTone singleTone) =>
{
    await contex.Response.WriteAsync(singleTone.GetGuid());
});



app.MapGet("/", () => "Hello World!");

app.Run();
