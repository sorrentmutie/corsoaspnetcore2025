

using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddSingleton<IMyNotification, EmailNotification>();
builder.Services.AddTransient<B>();
builder.Services.AddScoped<A>();
builder.Services.AddScoped<IClock, SystemClock>();
builder.Services.AddScoped<WelcomeMessage>();
builder.Services.Configure<PositionOptions>
    (builder.Configuration.GetSection(PositionOptions.Position));


var app = builder.Build();

//app.MapGet("/", 
//    (IMyNotification notification, A a, WelcomeMessage w) => {
//        // var b = new B();
//        //var smsNotification = new SmsNotification();    
//        //var a = new A(b,notification);
//        var message = w.Welcome() + ", " +   a.DoSomething() + " Hello World!";
//        return message;
//    }
//);

//app.MapGet("/", (IConfiguration configuration) =>
//{
//    // var result = configuration["Chiave"];
//    //var result = configuration["ChiaveComplessa:B:C:D"];

//    //var positionOptions = new PositionOptions();
//    //configuration.GetSection(PositionOptions.Position).Bind(positionOptions);
//    //var result = positionOptions.Title + " " + positionOptions.Name;
//    //return result;

//    //return result ?? "Non ho trovato la chiave";
//});

app.MapGet("/", (IOptions<PositionOptions> positionOptions) => { 
      return positionOptions.Value.Title + " " + positionOptions.Value.Name;
});


app.Run();

