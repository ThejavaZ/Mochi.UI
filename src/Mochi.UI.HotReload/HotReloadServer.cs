using System.Net;
using System.Text;
using System.Text.Json;

namespace Mochi.UI.HotReload;

/// <summary>
/// HTTP server that runs inside the application to accept hot reload commands.
/// </summary>
public sealed class HotReloadServer : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly Action _onRebuild;
    private readonly CancellationTokenSource _cts = new();
    private Task? _listenerTask;

    /// <summary>The port the server listens on.</summary>
    public int Port { get; }

    /// <summary>Whether the server is running.</summary>
    public bool IsRunning { get; private set; }

    /// <summary>
    /// Creates a hot reload server.
    /// </summary>
    /// <param name="port">Port to listen on. Default is 5173.</param>
    /// <param name="onRebuild">Callback invoked when a rebuild is requested.</param>
    public HotReloadServer(int port = 5173, Action? onRebuild = null)
    {
        Port = port;
        _onRebuild = onRebuild ?? (() => { });
    }

    /// <summary>
    /// Starts the server in the background. If the port is busy (another
    /// instance running), hot reload is disabled instead of crashing the app.
    /// </summary>
    public void Start()
    {
        try
        {
            _listener.Prefixes.Add($"http://localhost:{Port}/");
            _listener.Start();
        }
        catch (HttpListenerException)
        {
            Console.WriteLine(
                $"[Mochi] Hot reload port {Port} is busy — server disabled.");
            return;
        }

        IsRunning = true;

        _listenerTask = Task.Run(async () =>
        {
            while (!_cts.Token.IsCancellationRequested && _listener.IsListening)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    await HandleRequest(context);
                }
                catch (HttpListenerException)
                {
                    break;
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        });
    }

    /// <summary>
    /// Stops the server.
    /// </summary>
    public void Stop()
    {
        IsRunning = false;
        _cts.Cancel();
        try
        {
            _listener.Stop();
        }
        catch
        {
            // Already stopped
        }
    }

    public void Dispose()
    {
        Stop();
        _listener.Close();
        _cts.Dispose();
    }

    private async Task HandleRequest(HttpListenerContext context)
    {
        var request = context.Request;
        var response = context.Response;

        try
        {
            if (request.HttpMethod == "POST" && request.Url?.AbsolutePath == "/rebuild")
            {
                _onRebuild();
                await WriteJson(response, new { status = "ok" });
            }
            else if (request.HttpMethod == "GET" && request.Url?.AbsolutePath == "/health")
            {
                await WriteJson(response, new { status = "running", port = Port });
            }
            else
            {
                response.StatusCode = 404;
                await WriteJson(response, new { error = "Not found" });
            }
        }
        catch (Exception ex)
        {
            response.StatusCode = 500;
            await WriteJson(response, new { error = ex.Message });
        }
    }

    private static async Task WriteJson(HttpListenerResponse response, object data)
    {
        var json = JsonSerializer.Serialize(data);
        var bytes = Encoding.UTF8.GetBytes(json);
        response.ContentType = "application/json";
        response.ContentLength64 = bytes.Length;
        await response.OutputStream.WriteAsync(bytes);
        response.Close();
    }
}
