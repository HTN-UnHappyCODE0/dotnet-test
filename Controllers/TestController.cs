using Microsoft.AspNetCore.Mvc;

namespace test_01.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet("hello")]
    public string GetHello([FromQuery] string name, [FromQuery] int age)
    {
        return ($"Hello {name}, you are {age} years old!");
    }
}