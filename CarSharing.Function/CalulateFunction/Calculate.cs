using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace CarSharing.Function.CalulateFunction;

public class Calculate
{
    private readonly ILogger<Calculate> _logger;

    public Calculate(ILogger<Calculate> logger)
    {
        _logger = logger;
    }

    [Function("Calculate")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequest req)
    {
        CalculateReqBody? body;

        try
        {
            body = await req.ReadFromJsonAsync<CalculateReqBody>();
        }
        catch (JsonException)
        {
            return new BadRequestObjectResult(new ErrorResponse("Invalid JSON"));
        }

        if (body is null)
        {
            return new BadRequestObjectResult(new ErrorResponse("Body is required"));
        }

        var result = body.Operation switch
        {
            OperationEnum.Add => body.X + body.Y,
            OperationEnum.Substract => body.X - body.Y,
            OperationEnum.Divide => body.X / body.Y,
            OperationEnum.Multiply => body.X * body.Y,
            _ => throw new BadHttpRequestException("Operation type is invalid"),
        };

        return new OkObjectResult(result);
    }
}
