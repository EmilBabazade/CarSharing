namespace CarSharing.Function;
public class ErrorResponse(string error)
{
    public string Error { get; set; } = error;
}
