using Slice2.Services.Models;
using System.Net.Http.Json;

namespace Slice2.Services.Services;

public class JsonPlaceholderClient(HttpClient httpClient)
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<List<ExternalTodo>> GetTodosAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<ExternalTodo>>("todos") ?? [];
    }

    public async Task<ExternalTodo?> GetTodoByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<ExternalTodo>($"todos/{id}");
    }
}
