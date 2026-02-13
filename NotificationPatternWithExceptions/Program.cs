
var climateGetters = new List<GetClimate>
{
    new GetClimate("40.7128", "-74.0060"), // New York
    new GetClimate("34.0522", "-118.2437"), // Los Angeles
    new GetClimate("51.5074", "-0.1278") // London
};

var getterInfo = new GetterInfo(climateGetters);
var notification = await getterInfo.ExecuteAllAsync();

if (notification.HasErrors)
{
    Console.WriteLine("Ocurrieron algunos errores:");
    foreach (var error in notification.Errors)
    {
        Console.WriteLine($" - {error}");
    }
}
else
{
    Console.WriteLine("Todas las solicitudes fueron exitosas.");
}

public class GetterInfo
{
    private readonly List<GetClimate> _climateGetters = new();

    public GetterInfo(List<GetClimate> climateGetters) 
        => _climateGetters = climateGetters;

    public async Task<Notification> ExecuteAllAsync()
    {
        var notification = new Notification();
        foreach (var getter in _climateGetters)
        {
            var result = await getter.ExecuteAsync();
            if (result.HasErrors)
            {
                foreach (var error in result.Errors)
                {
                    notification.Add(error);
                }
            }
        }
        return notification;
    }
}

public class GetClimate
{
    private readonly HttpClient _http = new();
    private const string APIURL = "https://api.open-meteo.com/v1/forecast?current_weather=true";
    private string _lat;
    private string _long;

    public GetClimate(string lat, string lon)
    {
        _lat = lat;
        _long = lon;
    }

    public async Task<Notification> ExecuteAsync()
    {
        var notification = new Notification();
        try
        {
            var response = await _http.GetAsync($"{APIURL}&latitude={_lat}&longitude={_long}");
            if (!response.IsSuccessStatusCode)
            {
                notification.Add($"Error en API ({_lat}, {_long}): {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            notification.Add($"Error: {ex.Message}");
        }
        return notification;
    }
}

//Notification Pattern
public class Notification
{
    private readonly List<string> _errors = new();
    public IReadOnlyCollection<string> Errors => _errors.AsReadOnly();

    public bool HasErrors => _errors.Any();

    public void Add(string error)
    {
        _errors.Add(error);
    }


}