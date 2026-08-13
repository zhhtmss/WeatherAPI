var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();

app.Run(async context =>
{
    string city = context.Request.Query["city"];

    context.Response.ContentType = "text/html; charset=utf-8";

    await context.Response.WriteAsync("""
        <!DOCTYPE html>
        <html lang="uk">
        <head>
            <meta charset="UTF-8">
            <title>Погода</title>

            <style>
                body {
                    font-family: Arial;
                    text-align: center;
                    background: #e3f2fd;
                    padding: 40px;
                }

                input {
                    padding: 10px;
                    width: 250px;
                }

                button {
                    padding: 10px 20px;
                }

                a {
                    display: inline-block;
                    margin: 10px;
                    padding: 10px 20px;
                    background: white;
                    color: black;
                    text-decoration: none;
                    border-radius: 8px;
                }

                .weather {
                    margin: 30px auto;
                    padding: 20px;
                    background: white;
                    max-width: 400px;
                    border-radius: 15px;
                }

                .error {
                    color: red;
                }
            </style>
        </head>

        <body>

            <h1>🌤 Погода</h1>

            <form>
                <input 
                    type="text" 
                    name="city" 
                    placeholder="Введіть місто">

                <button type="submit">
                    Знайти
                </button>
            </form>

            <h2>Популярні міста</h2>

            <a href="/?city=Kyiv">Київ</a>
            <a href="/?city=Odesa">Одеса</a>
            <a href="/?city=Lviv">Львів</a>
            <a href="/?city=Kharkiv">Харків</a>
            <a href="/?city=London">Лондон</a>
            <a href="/?city=Paris">Париж</a>

        """);

        if (!string.IsNullOrEmpty(city))
        {
            string key = "3b6f4babb40d46d0957212349261308";

            HttpClient client = new HttpClient();

            string url =
                $"https://api.weatherapi.com/v1/current.json?key={key}&q={city}";

            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();

                using var data =
                    System.Text.Json.JsonDocument.Parse(json);

                string name = data.RootElement
                    .GetProperty("location")
                    .GetProperty("name")
                    .GetString();

                double temp = data.RootElement
                    .GetProperty("current")
                    .GetProperty("temp_c")
                    .GetDouble();

                string weather = data.RootElement
                    .GetProperty("current")
                    .GetProperty("condition")
                    .GetProperty("text")
                    .GetString();

                await context.Response.WriteAsync($"""

                <div class="weather">
                    <h2>{name}</h2>
                    <h1>{temp} °C</h1>
                    <p>{weather}</p>
                </div>

                """);
            }
            else
            {
                await context.Response.WriteAsync("""

                <h3 class="error">
                    Місто не знайдено!
                </h3>

                """);
            }
        }

        await context.Response.WriteAsync("""

        </body>
        </html>
        
        """);
});

app.Run();
