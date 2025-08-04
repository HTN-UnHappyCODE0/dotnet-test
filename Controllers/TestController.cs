using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using test_01.Db;

namespace test_01.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController(MyDb myDb) : ControllerBase
{
    [HttpGet("hello")]
    public object GetHello()
    {
        var prj = myDb.Project.ToList();
        return prj;
    }

    [HttpPost("hello")]
    public object PostHello([FromBody] PrjRequest request)
    {
        var prj = myDb.Project
            .Where(p => string.IsNullOrEmpty(request.Name) || EF.Functions.Like(p.ProjectName, $"%{request.Name}%"))
            .Select(p => new
            {
                p.ProjectId,
                p.ProjectName,
            })
            .ToList();
        return prj;
    }

    public record PrjRequest(string Name);
}