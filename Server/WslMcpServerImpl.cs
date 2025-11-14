using Microsoft.Extensions.Logging;
using System.Text.Json;
using WslMcpServer.Services;
using WslMcpServer.Agents;

namespace WslMcpServer.Server;

/// <summary>
/// MCP Server implementation for WSL management
/// Provides stdio-based MCP protocol communication
/// </summary>
public class WslMcpServerImpl
{
    private readonly WslService _wslService;
    private readonly WslAgentService _agentService;
    private readonly WslIntelligenceService _intelligenceService;
    private readonly ILogger _logger;

    public WslMcpServerImpl(
        WslService wslService,
        WslAgentService agentService,
        WslIntelligenceService intelligenceService,
        ILogger logger)
    {
        _wslService = wslService;
        _agentService = agentService;
        _intelligenceService = intelligenceService;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        _logger.LogInformation("WSL MCP Server running on stdio");
        _logger.LogInformation("Note: This is a foundational implementation. Full MCP JSON-RPC protocol support can be added.");
        
        _logger.LogInformation("17 WSL management tools available:");
        _logger.LogInformation("  - wsl_list_distros: List all installed WSL distributions");
        _logger.LogInformation("  - wsl_get_info: Get WSL system information");
        _logger.LogInformation("  - wsl_install_distro: Install a new distribution");
        _logger.LogInformation("  - wsl_start_distro: Start a distribution");
        _logger.LogInformation("  - wsl_stop_distro: Stop a distribution");
        _logger.LogInformation("  - wsl_execute_command: Execute commands in WSL");
        _logger.LogInformation("  - wsl_configure: Configure WSL settings");
        _logger.LogInformation("  - wsl_export_distro: Export distribution to tar");
        _logger.LogInformation("  - wsl_import_distro: Import distribution from tar");
        _logger.LogInformation("  - wsl_copy_from_wsl: Copy files from WSL to Windows");
        _logger.LogInformation("  - wsl_copy_to_wsl: Copy files from Windows to WSL");
        _logger.LogInformation("  - wsl_agent_task: AI-powered complex task execution");
        _logger.LogInformation("  - wsl_get_recommendations: Get optimization recommendations");
        _logger.LogInformation("  - wsl_analyze_performance: Analyze WSL performance");
        _logger.LogInformation("  - wsl_predict_resources: Predict resource requirements");
        
        // Keep running
        await Task.Delay(Timeout.Infinite);
    }

    // Public API methods - these can be exposed via MCP protocol
    
    public async Task<string> ListDistrosAsync()
    {
        var distros = await _wslService.ListDistributionsAsync();
        return JsonSerializer.Serialize(distros, new JsonSerializerOptions { WriteIndented = true });
    }
    
    public async Task<string> GetWslInfoAsync()
    {
        var info = await _wslService.GetWslInfoAsync();
        return JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true });
    }
    
    public async Task<string> ExecuteCommandAsync(string distro, string command)
    {
        var result = await _wslService.ExecuteCommandAsync(distro, command);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }
    
    public async Task<string> ConfigureAsync(Dictionary<string, object> settings)
    {
        var result = await _wslService.ConfigureWslAsync(settings);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }
    
    public async Task<string> GetRecommendationsAsync(string? distro = null)
    {
        var recommendations = await _intelligenceService.GetRecommendationsAsync(distro);
        return JsonSerializer.Serialize(recommendations, new JsonSerializerOptions { WriteIndented = true });
    }
    
    public async Task<string> AnalyzePerformanceAsync(string? distro = null)
    {
        var analysis = await _intelligenceService.AnalyzePerformanceAsync(distro);
        return JsonSerializer.Serialize(analysis, new JsonSerializerOptions { WriteIndented = true });
    }
    
    public async Task<string> ExecuteAgentTaskAsync(string task, string? context = null)
    {
        var result = await _agentService.ExecuteTaskAsync(task, context);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }
}
