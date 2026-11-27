using System.Net.Http;
using System.Net.Http.Json;
using BikeApplication.Models;

namespace BikeApplication.Services;

public class ApiService
{
    private readonly HttpClient _http;

    public ApiService()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5000/")
        };
    }

    public async Task<List<Component>> GetComponentsAsync()
    {
        var result = await _http.GetFromJsonAsync<List<Component>>("api/components");
        return result ?? new List<Component>();
    }
}