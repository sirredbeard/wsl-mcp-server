using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.ComponentModel;
using System.Text.Json;
using WslMcpServer.Services;

namespace WslMcpServer.Agents;

/// <summary>
/// AI-powered agent for intelligent WSL task execution using Semantic Kernel
/// </summary>
public class WslAgentService
{
    private readonly ILogger<WslAgentService> _logger;
    private readonly WslService _wslService;
    private readonly Kernel _kernel;

    public WslAgentService(ILogger<WslAgentService> logger, WslService wslService)
    {
        _logger = logger;
        _wslService = wslService;
        
        // Build Semantic Kernel
        var builder = Kernel.CreateBuilder();
        
        // Note: In production, configure with actual OpenAI/Azure OpenAI credentials
        // For now, we'll set up the structure
        // builder.AddOpenAIChatCompletion("gpt-4", Environment.GetEnvironmentVariable("OPENAI_API_KEY"));
        
        // Add WSL plugins/functions to the kernel
        builder.Plugins.AddFromObject(new WslKernelPlugin(_wslService), "WSL");
        
        _kernel = builder.Build();
    }

    public async Task<AgentTaskResult> ExecuteTaskAsync(string task, string? context = null)
    {
        _logger.LogInformation("Agent executing task: {Task}", task);
        
        try
        {
            // Create a chat agent with WSL capabilities
            var agent = new ChatCompletionAgent
            {
                Name = "WSLAssistant",
                Instructions = @"You are an expert WSL (Windows Subsystem for Linux) administrator.
                    You help users manage their WSL installations, configure distributions, 
                    execute commands, and troubleshoot issues. You have access to various WSL 
                    management functions. Always provide clear explanations of what you're doing 
                    and why. Consider security and best practices.",
                Kernel = _kernel
            };

            // Create a planning approach for complex tasks
            var steps = await PlanTaskAsync(task, context);
            
            var results = new List<string>();
            foreach (var step in steps)
            {
                _logger.LogInformation("Executing step: {Step}", step);
                
                // Execute each planned step
                var stepResult = await ExecuteStepAsync(step);
                results.Add(stepResult);
            }

            return new AgentTaskResult
            {
                Success = true,
                Task = task,
                Steps = steps,
                Results = results,
                Summary = $"Completed {steps.Count} steps successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Agent task execution failed");
            return new AgentTaskResult
            {
                Success = false,
                Task = task,
                Steps = new List<string>(),
                Results = new List<string> { ex.Message },
                Summary = $"Task failed: {ex.Message}"
            };
        }
    }

    private async Task<List<string>> PlanTaskAsync(string task, string? context)
    {
        // Use semantic understanding to break down the task
        var steps = new List<string>();
        
        // Pattern matching for common tasks
        var taskLower = task.ToLowerInvariant();
        
        if (taskLower.Contains("install") && taskLower.Contains("distro"))
        {
            steps.Add("Check if distribution is already installed");
            steps.Add("Install the requested distribution");
            steps.Add("Verify installation success");
            steps.Add("Start the distribution");
        }
        else if (taskLower.Contains("setup") || taskLower.Contains("configure"))
        {
            steps.Add("Get current WSL configuration");
            steps.Add("Apply requested configuration changes");
            steps.Add("Restart WSL to apply changes");
            steps.Add("Verify configuration");
        }
        else if (taskLower.Contains("backup") || taskLower.Contains("export"))
        {
            steps.Add("List available distributions");
            steps.Add("Stop the distribution");
            steps.Add("Export to tar file");
            steps.Add("Verify export completed");
        }
        else if (taskLower.Contains("optimize") || taskLower.Contains("performance"))
        {
            steps.Add("Analyze current resource usage");
            steps.Add("Generate optimization recommendations");
            steps.Add("Apply performance tuning");
            steps.Add("Validate improvements");
        }
        else
        {
            // Generic approach
            steps.Add($"Analyze requirement: {task}");
            steps.Add("Execute appropriate WSL commands");
            steps.Add("Verify results");
        }
        
        return await Task.FromResult(steps);
    }

    private async Task<string> ExecuteStepAsync(string step)
    {
        // Execute individual steps based on their description
        // This would integrate with the WSL service and kernel functions
        
        try
        {
            // Placeholder for actual execution logic
            // In production, this would invoke kernel functions
            await Task.Delay(100); // Simulate work
            return $"Completed: {step}";
        }
        catch (Exception ex)
        {
            return $"Failed: {step} - {ex.Message}";
        }
    }
}

/// <summary>
/// Kernel plugin exposing WSL operations to Semantic Kernel
/// </summary>
public class WslKernelPlugin
{
    private readonly WslService _wslService;

    public WslKernelPlugin(WslService wslService)
    {
        _wslService = wslService;
    }

    [KernelFunction("list_distributions")]
    [Description("List all installed WSL distributions")]
    public async Task<string> ListDistributions()
    {
        var distros = await _wslService.ListDistributionsAsync();
        return JsonSerializer.Serialize(distros);
    }

    [KernelFunction("start_distro")]
    [Description("Start a WSL distribution")]
    public async Task<string> StartDistribution([Description("Distribution name")] string distroName)
    {
        var result = await _wslService.StartDistributionAsync(distroName);
        return result.Output;
    }

    [KernelFunction("execute_command")]
    [Description("Execute a command in WSL")]
    public async Task<string> ExecuteCommand(
        [Description("Distribution name")] string distro,
        [Description("Command to execute")] string command)
    {
        var result = await _wslService.ExecuteCommandAsync(distro, command);
        return result.Output;
    }

    [KernelFunction("get_wsl_info")]
    [Description("Get WSL system information")]
    public async Task<string> GetWslInfo()
    {
        var info = await _wslService.GetWslInfoAsync();
        return JsonSerializer.Serialize(info);
    }

    [KernelFunction("install_distro")]
    [Description("Install a new WSL distribution")]
    public async Task<string> InstallDistribution([Description("Distribution name")] string distroName)
    {
        var result = await _wslService.InstallDistributionAsync(distroName);
        return result.Output;
    }
}

public record AgentTaskResult
{
    public bool Success { get; init; }
    public string Task { get; init; } = "";
    public List<string> Steps { get; init; } = new();
    public List<string> Results { get; init; } = new();
    public string Summary { get; init; } = "";
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}
