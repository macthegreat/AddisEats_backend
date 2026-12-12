using AddisEats.Api.Models;
using Microsoft.AspNetCore.Mvc;
using AddisEats.Api.Models.AI;
using AddisEats.Api.Service.AiServices;
using AddisEats.Api.DTOs.CompliantDTOs;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("v1/api/[controller]")]

public class AiController : ControllerBase
{
    private readonly IAiService _aiService;

    public AiController(IAiService aiService, CancellationToken ct)
    {
        _aiService = aiService;
    }

    [HttpPost("classify")]
        public async Task<ActionResult<Classification>> classify([FromBody] ComplentRequestDto complientrequestDto, CancellationToken ct)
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
        catch (HttpRequestException)
        {
            return Problem(
                statusCode:statusCodes.Status504GetWayTimeout,
                title:"Ai provider does not exist",
                detail:"the ai service is currently out of service"
            );
        }
        catch (InvalidOperationException)
        {
             return Problem(
                statusCode:statusCodes.Status504GetWayTimeout,
                title:"Ai provider does not exist",
                detail:"the ai service is currently out of service"
            );   
        }
    } 
}
