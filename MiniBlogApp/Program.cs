var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var viewCounter = 0;

app.Use(async (HttpContext context, RequestDelegate next) =>
{
    var path = (context.Request.Path.Value ?? string.Empty).TrimEnd('/').ToLowerInvariant();

    if (path == "/counter")
    {
        viewCounter++;
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync($"This endpoint has been visited {viewCounter} time(s).\n");
        return;
    }

    if (path == "/datetime")
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync(DateTime.Now.ToString("O"));
        return;
    }

    if (path == "/date")
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync(DateTime.Now.ToString("yyyy-MM-dd"));
        return;
    }

    if (path == "/objects")
    {
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync("<html><head><meta charset=\"utf-8\"><title>10 Objects</title></head><body>");
        await context.Response.WriteAsync("<h1>10 Fun Objects</h1><ul>");

        for (var i = 1; i <= 10; i++)
        {
            await context.Response.WriteAsync($"<li>Object #{i}: <strong>Item {i}</strong> - random value {new Random().Next(100)}</li>");
        }

        await context.Response.WriteAsync("</ul></body></html>");
        return;
    }

    if (path == "/headers")
    {
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync("<html><head><meta charset=\"utf-8\"><title>Request Headers</title></head><body>");
        await context.Response.WriteAsync("<h1>Request Headers</h1><table border=\"1\" cellpadding=\"4\">\n<tr><th>Header</th><th>Value(s)</th></tr>");

        foreach (var header in context.Request.Headers)
        {
            var value = string.Join(", ", header.Value.Select(v => v ?? string.Empty));
            await context.Response.WriteAsync($"<tr><td>{System.Net.WebUtility.HtmlEncode(header.Key)}</td><td>{System.Net.WebUtility.HtmlEncode(value)}</td></tr>\n");
        }

        await context.Response.WriteAsync("</table></body></html>");
        return;
    }

    if (path == "/profile")
    {
        var q = context.Request.Query;
        string name = q["name"].FirstOrDefault() ?? string.Empty;
        string surname = q["surname"].FirstOrDefault() ?? string.Empty;
        string trait1 = q["trait1"].FirstOrDefault() ?? "-";
        string trait2 = q["trait2"].FirstOrDefault() ?? "-";
        string trait3 = q["trait3"].FirstOrDefault() ?? "-";
        string trait4 = q["trait4"].FirstOrDefault() ?? "-";
        string trait5 = q["trait5"].FirstOrDefault() ?? "-";

        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync("<html><head><meta charset=\"utf-8\"><title>User Profile</title>");
        await context.Response.WriteAsync("<style>body{font-family:Segoe UI,system-ui,sans-serif;color:#222;} .card{max-width:720px;margin:1.5rem auto;padding:1.2rem;border:1px solid #ccc;border-radius:12px;background:#fafafa;} .card h1{margin-top:0;} ul{padding-left:1.2rem;}</style></head><body>");
        await context.Response.WriteAsync("<div class=\"card\"><h1>Уявний профіль</h1>");
        await context.Response.WriteAsync($"<p><strong>Ім'я:</strong> {System.Net.WebUtility.HtmlEncode(name)}<br/><strong>Прізвище:</strong> {System.Net.WebUtility.HtmlEncode(surname)}</p>");
        await context.Response.WriteAsync("<h2>Характеристики</h2><ul>");
        await context.Response.WriteAsync($"<li><strong>Trait 1:</strong> {System.Net.WebUtility.HtmlEncode(trait1)}</li>");
        await context.Response.WriteAsync($"<li><strong>Trait 2:</strong> {System.Net.WebUtility.HtmlEncode(trait2)}</li>");
        await context.Response.WriteAsync($"<li><strong>Trait 3:</strong> {System.Net.WebUtility.HtmlEncode(trait3)}</li>");
        await context.Response.WriteAsync($"<li><strong>Trait 4:</strong> {System.Net.WebUtility.HtmlEncode(trait4)}</li>");
        await context.Response.WriteAsync($"<li><strong>Trait 5:</strong> {System.Net.WebUtility.HtmlEncode(trait5)}</li>");
        await context.Response.WriteAsync("</ul>");
        await context.Response.WriteAsync("<p>Наприклад: /profile?name=Ivan&surname=Petrov&trait1=Стриманий&trait2=Креативний&trait3=Пунктуальний&trait4=Допитливий&trait5=Терплячий</p>");
        await context.Response.WriteAsync("</div></body></html>");
        return;
    }

    // Якщо шлях не співпав з жодним з обробників, повертаємо 404
    context.Response.StatusCode = 404;
    context.Response.ContentType = "text/plain; charset=utf-8";
    await context.Response.WriteAsync("Endpoint not found. Try: /counter, /datetime, /date, /objects, /headers, /profile");
});

app.Run();
