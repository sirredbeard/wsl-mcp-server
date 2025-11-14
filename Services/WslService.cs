using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace WslMcpServer.Services;

/// <summary>
/// Core service for WSL operations using Windows native wsl.exe
/// </summary>
public class WslService
{
    private readonly ILogger<WslService> _logger;
    private const string WslExecutable = "wsl.exe";

    public WslService(ILogger<WslService> logger)
    {
        _logger = logger;
    }

    public async Task<List<WslDistribution>> ListDistributionsAsync()
    {
        _logger.LogInformation("Listing WSL distributions");
        var result = await ExecuteWslCommandAsync("--list --verbose");
        
        var distros = new List<WslDistribution>();
        var lines = result.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        
        // Skip header line
        foreach (var line in lines.Skip(1))
        {
            var parts = line.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3)
            {
                distros.Add(new WslDistribution
                {
                    Name = parts[0].Replace("*", "").Trim(),
                    IsDefault = line.Contains("*"),
                    State = parts[1],
                    Version = parts[2]
                });
            }
        }
        
        return distros;
    }

    public async Task<WslInfo> GetWslInfoAsync()
    {
        _logger.LogInformation("Getting WSL system information");
        
        var versionResult = await ExecuteWslCommandAsync("--version");
        var statusResult = await ExecuteWslCommandAsync("--status");
        
        return new WslInfo
        {
            Version = versionResult.Output,
            Status = statusResult.Output,
            Timestamp = DateTime.UtcNow
        };
    }

    public async Task<CommandResult> InstallDistributionAsync(string distroName)
    {
        _logger.LogInformation("Installing WSL distribution: {Distro}", distroName);
        return await ExecuteWslCommandAsync($"--install {distroName}");
    }

    public async Task<CommandResult> StartDistributionAsync(string distroName)
    {
        _logger.LogInformation("Starting WSL distribution: {Distro}", distroName);
        return await ExecuteWslCommandAsync($"-d {distroName} --exec true");
    }

    public async Task<CommandResult> StopDistributionAsync(string distroName)
    {
        _logger.LogInformation("Stopping WSL distribution: {Distro}", distroName);
        return await ExecuteWslCommandAsync($"--terminate {distroName}");
    }

    public async Task<CommandResult> ExecuteCommandAsync(string distro, string command)
    {
        _logger.LogInformation("Executing command in {Distro}: {Command}", distro, command);
        var args = string.IsNullOrEmpty(distro) 
            ? $"--exec {command}" 
            : $"-d {distro} --exec {command}";
        return await ExecuteWslCommandAsync(args);
    }

    public async Task<CommandResult> ConfigureWslAsync(Dictionary<string, object> settings)
    {
        _logger.LogInformation("Configuring WSL settings");
        
        var wslConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            ".wslconfig"
        );
        
        var configContent = new StringBuilder();
        configContent.AppendLine("[wsl2]");
        
        foreach (var setting in settings)
        {
            configContent.AppendLine($"{setting.Key}={setting.Value}");
        }
        
        try
        {
            await File.WriteAllTextAsync(wslConfigPath, configContent.ToString());
            
            // Shutdown WSL to apply changes
            await ExecuteWslCommandAsync("--shutdown");
            
            return new CommandResult
            {
                Success = true,
                Output = $"Configuration written to {wslConfigPath}. WSL restarted.",
                ExitCode = 0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to configure WSL");
            return new CommandResult
            {
                Success = false,
                Output = ex.Message,
                ExitCode = -1
            };
        }
    }

    public async Task<CommandResult> ExportDistributionAsync(string distro, string outputPath)
    {
        _logger.LogInformation("Exporting distribution {Distro} to {Path}", distro, outputPath);
        return await ExecuteWslCommandAsync($"--export {distro} \"{outputPath}\"");
    }

    public async Task<CommandResult> ImportDistributionAsync(string distro, string tarPath, string installPath)
    {
        _logger.LogInformation("Importing distribution {Distro} from {TarPath} to {InstallPath}", 
            distro, tarPath, installPath);
        return await ExecuteWslCommandAsync($"--import {distro} \"{installPath}\" \"{tarPath}\"");
    }

    public async Task<CommandResult> CopyFromWslAsync(string distro, string wslPath, string windowsPath)
    {
        _logger.LogInformation("Copying from WSL {WslPath} to Windows {WindowsPath}", wslPath, windowsPath);
        
        // Use wsl path conversion
        var convertResult = await ExecuteWslCommandAsync($"-d {distro} wslpath -w '{wslPath}'");
        if (convertResult.Success)
        {
            var sourcePath = convertResult.Output.Trim();
            try
            {
                if (File.Exists(sourcePath))
                {
                    File.Copy(sourcePath, windowsPath, true);
                }
                else if (Directory.Exists(sourcePath))
                {
                    CopyDirectory(sourcePath, windowsPath);
                }
                
                return new CommandResult { Success = true, Output = "Copy completed successfully", ExitCode = 0 };
            }
            catch (Exception ex)
            {
                return new CommandResult { Success = false, Output = ex.Message, ExitCode = -1 };
            }
        }
        
        return convertResult;
    }

    public async Task<CommandResult> CopyToWslAsync(string distro, string windowsPath, string wslPath)
    {
        _logger.LogInformation("Copying from Windows {WindowsPath} to WSL {WslPath}", windowsPath, wslPath);
        
        var command = $"cp -r '{windowsPath.Replace("\\", "/")}' '{wslPath}'";
        return await ExecuteCommandAsync(distro, command);
    }

    private async Task<CommandResult> ExecuteWslCommandAsync(string arguments)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = WslExecutable,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        try
        {
            using var process = Process.Start(startInfo);
            if (process == null)
            {
                return new CommandResult { Success = false, Output = "Failed to start process", ExitCode = -1 };
            }

            var output = await process.StandardOutput.ReadToEndAsync();
            var error = await process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            var result = new CommandResult
            {
                Success = process.ExitCode == 0,
                Output = string.IsNullOrEmpty(output) ? error : output,
                ExitCode = process.ExitCode
            };

            _logger.LogDebug("WSL command executed: {Args}, Exit Code: {Code}", arguments, process.ExitCode);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to execute WSL command: {Args}", arguments);
            return new CommandResult { Success = false, Output = ex.Message, ExitCode = -1 };
        }
    }

    private void CopyDirectory(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);
        
        foreach (var file in Directory.GetFiles(sourceDir))
        {
            var destFile = Path.Combine(destDir, Path.GetFileName(file));
            File.Copy(file, destFile, true);
        }
        
        foreach (var dir in Directory.GetDirectories(sourceDir))
        {
            var destSubDir = Path.Combine(destDir, Path.GetFileName(dir));
            CopyDirectory(dir, destSubDir);
        }
    }
}

public record WslDistribution
{
    public string Name { get; init; } = "";
    public bool IsDefault { get; init; }
    public string State { get; init; } = "";
    public string Version { get; init; } = "";
}

public record WslInfo
{
    public string Version { get; init; } = "";
    public string Status { get; init; } = "";
    public DateTime Timestamp { get; init; }
}

public record CommandResult
{
    public bool Success { get; init; }
    public string Output { get; init; } = "";
    public int ExitCode { get; init; }
}
