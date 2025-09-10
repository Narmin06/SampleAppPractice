using SampleAppPractice.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var app = builder.Build();


builder.Services.AddSingleton<IMessanger, Messanger>();
builder.Services.AddSingleton<IMessageFactory, MessageFactory>();
builder.Services.AddSingleton<ISmtpClient, SmtpClientt>();
builder.Services.AddSingleton(settings => new SmtpSettings
{
    Host = "smtp.example.com",
    Port = 25
});


app.MapDefaultControllerRoute();

app.Run();
