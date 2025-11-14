# WSL MCP Server - Example Usage

This document provides practical examples of using the WSL MCP Server.

## Quick Start

### 1. Start the Server
```powershell
cd d:\wsl-mcp-agent
dotnet run
```

The server will start and listen on stdio for MCP protocol messages.

### 2. Connect from MCP Client
Configure your MCP client (e.g., Claude Desktop, MCP CLI) to use this server:

```json
{
  "mcpServers": {
    "wsl-manager": {
      "command": "dotnet",
      "args": ["run", "--project", "d:/wsl-mcp-agent/WslMcpServer.csproj"]
    }
  }
}
```

## Common Workflows

### Workflow 1: Setting Up a New Development Environment

**Goal**: Install Ubuntu, configure it for web development, and set up Node.js

```json
// Step 1: Check what's installed
{"tool": "wsl_list_distros"}

// Step 2: Install Ubuntu if needed
{"tool": "wsl_install_distro", "arguments": {"distro": "Ubuntu"}}

// Step 3: Configure resources for development
{"tool": "wsl_configure", "arguments": {
  "settings": {
    "memory": "8GB",
    "processors": "4",
    "swap": "2GB"
  }
}}

// Step 4: Start the distribution
{"tool": "wsl_start_distro", "arguments": {"distro": "Ubuntu"}}

// Step 5: Install Node.js
{"tool": "wsl_execute_command", "arguments": {
  "distro": "Ubuntu",
  "command": "curl -fsSL https://deb.nodesource.com/setup_lts.x | sudo -E bash - && sudo apt-get install -y nodejs"
}}

// Step 6: Verify installation
{"tool": "wsl_execute_command", "arguments": {
  "distro": "Ubuntu",
  "command": "node --version && npm --version"
}}
```

### Workflow 2: Using AI Agent for Complex Setup

**Goal**: Let the AI agent handle the entire setup automatically

```json
{"tool": "wsl_agent_task", "arguments": {
  "task": "Set up a complete Python data science environment in Ubuntu with Jupyter, pandas, numpy, matplotlib, and scikit-learn",
  "context": "Make sure to use Python 3.11 or later and set up a virtual environment"
}}
```

The agent will:
1. Check if Ubuntu is installed
2. Install Python and pip
3. Create a virtual environment
4. Install all requested packages
5. Verify the installation
6. Provide next steps

### Workflow 3: Performance Optimization

**Goal**: Analyze and optimize WSL performance

```json
// Step 1: Get AI recommendations
{"tool": "wsl_get_recommendations", "arguments": {"distro": "Ubuntu"}}

// Step 2: Analyze current performance
{"tool": "wsl_analyze_performance", "arguments": {"distro": "Ubuntu"}}

// Step 3: Get resource predictions for your workload
{"tool": "wsl_predict_resources", "arguments": {
  "distro": "Ubuntu",
  "workload": "Running Docker with 5-10 microservices"
}}

// Step 4: Apply recommended configuration
{"tool": "wsl_configure", "arguments": {
  "settings": {
    "memory": "16GB",
    "processors": "6",
    "swap": "8GB",
    "nestedVirtualization": "true"
  }
}}
```

### Workflow 4: Backup and Clone Distribution

**Goal**: Create a backup and then clone your development environment

```json
// Step 1: Stop the distribution
{"tool": "wsl_stop_distro", "arguments": {"distro": "Ubuntu"}}

// Step 2: Export to backup
{"tool": "wsl_export_distro", "arguments": {
  "distro": "Ubuntu",
  "output_path": "C:\\Backups\\ubuntu-dev-2024-11-14.tar"
}}

// Step 3: Import as a new instance
{"tool": "wsl_import_distro", "arguments": {
  "distro": "Ubuntu-Dev-Clone",
  "tar_path": "C:\\Backups\\ubuntu-dev-2024-11-14.tar",
  "install_path": "C:\\WSL\\Ubuntu-Dev-Clone"
}}

// Step 4: Start the clone
{"tool": "wsl_start_distro", "arguments": {"distro": "Ubuntu-Dev-Clone"}}
```

### Workflow 5: Cross-Platform File Management

**Goal**: Share files between Windows and WSL

```json
// Copy Windows project to WSL
{"tool": "wsl_copy_to_wsl", "arguments": {
  "distro": "Ubuntu",
  "windows_path": "C:\\Projects\\MyApp",
  "wsl_path": "/home/user/projects/myapp"
}}

// Work in WSL...
{"tool": "wsl_execute_command", "arguments": {
  "distro": "Ubuntu",
  "command": "cd /home/user/projects/myapp && npm install && npm run build"
}}

// Copy results back to Windows
{"tool": "wsl_copy_from_wsl", "arguments": {
  "distro": "Ubuntu",
  "wsl_path": "/home/user/projects/myapp/dist",
  "windows_path": "C:\\Projects\\MyApp\\dist"
}}
```

### Workflow 6: Multi-Distribution Testing

**Goal**: Test your application across multiple Linux distributions

```json
// Install multiple distributions
{"tool": "wsl_install_distro", "arguments": {"distro": "Ubuntu"}}
{"tool": "wsl_install_distro", "arguments": {"distro": "Debian"}}
{"tool": "wsl_install_distro", "arguments": {"distro": "Alpine"}}

// Copy test script to each
{"tool": "wsl_copy_to_wsl", "arguments": {
  "distro": "Ubuntu",
  "windows_path": "C:\\Tests\\test-script.sh",
  "wsl_path": "/tmp/test-script.sh"
}}

// Run tests in each distribution
{"tool": "wsl_execute_command", "arguments": {
  "distro": "Ubuntu",
  "command": "bash /tmp/test-script.sh"
}}

{"tool": "wsl_execute_command", "arguments": {
  "distro": "Debian",
  "command": "bash /tmp/test-script.sh"
}}

{"tool": "wsl_execute_command", "arguments": {
  "distro": "Alpine",
  "command": "bash /tmp/test-script.sh"
}}
```

## Integration Examples

### Example: Claude Desktop Configuration

Add to your Claude Desktop config:

**Windows**: `%APPDATA%\Claude\claude_desktop_config.json`

```json
{
  "mcpServers": {
    "wsl-manager": {
      "command": "dotnet",
      "args": ["run", "--project", "d:/wsl-mcp-agent/WslMcpServer.csproj"],
      "env": {
        "OPENAI_API_KEY": "your-key-here"
      }
    }
  }
}
```

### Example: PowerShell Automation

```powershell
# Start the MCP server in background
Start-Process -FilePath "dotnet" -ArgumentList "run --project d:\wsl-mcp-agent\WslMcpServer.csproj" -NoNewWindow

# Use the MCP CLI or API to interact
# (Requires MCP client library)
```

### Example: GitHub Actions Integration

```yaml
name: Test on WSL
on: [push]
jobs:
  test:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v3
      
      - name: Setup WSL MCP Server
        run: |
          cd d:\wsl-mcp-agent
          dotnet build
          
      - name: Configure WSL
        run: |
          # Use MCP tools via CLI
          # wsl-mcp-cli call wsl_configure '{"settings": {"memory": "4GB"}}'
```

## Tips and Best Practices

### 1. Resource Management
- Start with conservative resource allocations
- Use `wsl_analyze_performance` regularly
- Apply recommendations from `wsl_get_recommendations`

### 2. Agent Tasks
- Be specific in task descriptions
- Provide context for better planning
- Review agent plans before executing critical operations

### 3. Backup Strategy
- Export distributions before major changes
- Keep dated backups: `ubuntu-YYYY-MM-DD.tar`
- Store backups on separate drive

### 4. Performance Monitoring
```json
// Set up regular monitoring
{"tool": "wsl_analyze_performance", "arguments": {"distro": "Ubuntu"}}

// Get predictions for capacity planning
{"tool": "wsl_predict_resources", "arguments": {
  "distro": "Ubuntu",
  "workload": "Current workload + 50% growth"
}}
```

### 5. Security Considerations
- Keep WSL distributions updated
- Use separate distributions for different security contexts
- Regularly backup sensitive environments
- Limit resource allocation for untrusted workloads

## Advanced Scenarios

### Scenario: Automated Dev Environment Provisioning

Create a script that:
1. Detects if required distribution exists
2. Installs and configures if missing
3. Sets up tools and dependencies
4. Verifies everything is working

```json
{"tool": "wsl_agent_task", "arguments": {
  "task": "Create a complete development environment for Node.js microservices with Docker, Git, VS Code Server, and all necessary tools. If Ubuntu already exists, update it. Otherwise install fresh.",
  "context": "This is for a team of 5 developers. Each needs to be able to run 3-5 containers simultaneously."
}}
```

### Scenario: CI/CD Pipeline Integration

Use WSL MCP Server in your build pipeline:
1. Provision clean environment
2. Run tests
3. Export results
4. Clean up

---

For more information, see the main README.md file.
