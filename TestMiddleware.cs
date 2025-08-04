namespace test_01;

public class TestMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine(context.Connection.Id + " passed through TestMiddleware");
        var content = await new StreamReader(context.Request.Body).ReadToEndAsync();
        context.Request.Body = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(content));
        Console.WriteLine("Request Body: " + content);
        // Reset the request body stream position to allow further processing
        context.Request.Body.Position = 0;
        await next(context);
    }
}