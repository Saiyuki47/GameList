var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

//1. Checkt alles was von ControllerBase erbt.
//2. Schaut sich dann die Attribute an z.B. [Route("[controller]")]. 
//Btw der Platzhalter [controller] wird durch den Klassennamen ohne das Wort Controller ersetzt -> Aus WeatherForecastController wird WeatherForecast
//3. Dann schaut es sich die Methoden an z.B. [HttpGet(Name = "GetWeatherForecast")]. [HttpGet] ist für die GET Methode zuständig.
//4. Daraus entsteht dann in einer internen Liste GET /WeatherForecast -> WeatherForecastController.Get()
//Bei jeder Anfrage wird dann in dieser Liste nachgeschaut ob es eine passende Route gibt
app.MapControllers();

app.Run();
