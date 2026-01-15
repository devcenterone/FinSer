using Microsoft.Extensions.Options;

public class MyApiService
{
    private readonly ApiSettings _settings;
    private readonly ILogger<MyApiService> _logger;
    
    public MyApiService( IOptions<ApiSettings> optionsSnapshot, ILogger<MyApiService> logger )
    {
        _settings = optionsSnapshot.Value;
        _logger = logger;
    }

  public async Task<string> CallApi()
    {
        _logger.LogInformation(
            $"Using settings: MaxRetries={_settings.MaxRetries}, " +
            $"Timeout={_settings.TimeoutSeconds}, URL={_settings.ApiUrl}");
        
        // Your API logic here
        return "Success";
    }

}