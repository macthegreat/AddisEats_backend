using AddisEats.Api.Models.AI;
using Microsoft.VisualBasic;


namespace AddisEats.Api.Service.AiServices;

public interface IAiService
{
     Task<Classification> ClassifyComplaintAsync(string Complaint , CancellationToken ct);
}