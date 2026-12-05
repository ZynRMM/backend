using System.CommandLine;
using Zyn.CLI.Subcommand.Admin;
using DotNetEnv;
using Zyn.Infra;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Zyn.Infra.Service;

public partial class Program
{
    private static async Task<int> Main(string[] args)
    {
        Env.Load();
        IConfiguration configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();
        ServiceCollection services = new ServiceCollection();
        services.AddInfrastructure(configuration);
        await using var provider = services.BuildServiceProvider();
        RootCommand root = new("Zyn CLI");

        root.Subcommands.Add(Admin.command(provider.GetRequiredService<UserService>()));
        return await root.Parse(args).InvokeAsync();
    }
}
