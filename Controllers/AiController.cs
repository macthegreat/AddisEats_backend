using AddisEatis.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("v1/api/[controller]")]

public class AiController : ControllerBase
{
    private readonly IAiServices _aiService;

    public AiController(IAiService aiService, CancellationToken ct)
    {
        _aiService = aiService;
    }


    [HttpPost("classify")]

    public async Task<ActionResult<Classification>> classify([FromBody] ComplientrequestDto complientrequestDto, CancellationToken ct)
    {
        try
        {
            var result =await _aiService.ClassifyComplientAsync(request.Complaint,  ct);
            return Ok(result);
        }
        catch(TaskCanceledException) when(!ct.IsCancellationRequested)
        {
            return Problem(
                statusCode:statusCodes.Status504GetWayTimeout,
                title:"Ai provider does not exist",
                detail:"the ai service is currently out of service"
            );
        }
    } 
}
