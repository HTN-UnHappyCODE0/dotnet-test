using System.Text.Json.Nodes;

namespace test_01;

public class Test2Middleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine(context.Connection.Id + " passed through TestMiddleware 2");
        if (context.Request.Method == HttpMethod.Post.Method)
        {
            var content = await new StreamReader(context.Request.Body).ReadToEndAsync();
            Console.WriteLine("Request Body: " + content);
            // Reset the request body stream position to allow further processing
            
            
            var node = JsonNode.Parse(content);
            
            if (node is not null)
            {
                // Example: Log a specific property from the JSON body
                if (node["name"]?.ToString().Equals("break") ?? false)
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("Forbidden: 'break' is not allowed in the name field.");
                    return;
                }
                else
                {
                    node["name"] = "";
                }
                
            }
            else
            {
                Console.WriteLine("Failed to parse request body as JSON.");
            }
            context.Request.Body = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(node!.ToString()));
            context.Request.Body.Position = 0;
        }
        
        await next(context);
    }
}