using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;

namespace Mochi.UI.HotReload;

/// <summary>
/// Client that communicates with the HotReloadServer running inside the app.
/// </summary>
public sealed class HotReloadClient : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly int _port;

    /// <summary>
    /// Creates a hot reload client.
    /// </summary>
    /// <param name="port">Port the server is listening on.</param>
    public HotReloadClient(int port = 5173)
    {
        _port = port;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri($"http://localhost:{port}"),
            Timeout = TimeSpan.FromSeconds(5)
        };
    }

    /// <summary>
    /// Checks if the hot reload server is running.
    /// </summary>
    public async Task<bool> IsServerRunningAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/health");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Sends a rebuild command to the running application.
    /// </summary>
    public async Task<bool> RequestRebuildAsync()
    {
        try
        {
            var response = await _httpClient.PostAsync("/rebuild", null);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public void Dispose() => _httpClient.Dispose();
}
