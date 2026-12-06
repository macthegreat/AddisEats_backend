// using AddisEats.Api.Models.Notifications;
// using AddisEats.Api.Services.NotificationServices;
// using Microsoft.AspNetCore.Mvc;

// namespace AddisEats.Api.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// public class EmailController : ControllerBase
// {
//     //private readonly IEmailSender _emailSender;
//     private readonly OrderConfirmationEmailService _emailSender;

//     public EmailController(OrderConfirmationEmailService emailSender)
//     {
//         _emailSender = emailSender;
//     }

//     [HttpPost("order-confirmation")]
//     public async Task<IActionResult> SendEmail( CancellationToken ct)
//     {
//        var result = await _emailSender.SendTestAsync(ct);

//         return Ok(result);
//     }
// }

// // this file is for testing the email service, it will be removed in production