using AddisEats.Api.Models.AI;

namespace AddisEats.Api.Services.AiServices;

public class AiService : IAiService
{
    private readonly HttpClient _httpClient;
    private readonly string _model;

    public AiService(HttpClient httpClient , IConfigration configration)
    {
        _httpClient = httpClient;
        _model = configration["Gemini:Model"];
    }
    private const string SystemPrompt = """
        you classify customer comlients for Addis Eats,
        a food delivery app in Adis Ababa.

        classify the customer's complient into exactly one of these categories.

        Late
        MissingItem
        FoodQuality
        Payment
        Delivery
        Other

        Instructions:
        -return only the requested JSON structure


    """;

    public async Task<Classification> ClassifyComplaintAsync(string Complaint,CancellationToken ct)
    {
        
    }
}