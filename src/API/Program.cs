using Zyn.API.Filter;
using Zyn.Infra;
using Microsoft.OpenApi;
public partial class Program
{
    private static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        builder.Services.AddGrpc();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddExceptionHandler<ExceptionFilter>();

        builder.Services.AddOpenApi(
            options =>
            {
                options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0;
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                    {
                        document.Info.Title = "Zyn RMM";
                        document.Info.Version = "1.0.0";
                        return Task.CompletedTask;
                    }
                );
            }
        );

        builder.Services.AddControllers(
            options =>
            {
                options.Filters.Add<ResponseFilter>();
            }
        );

        builder.Services.AddProblemDetails();

        WebApplication app = builder.Build();

        if (!app.Environment.IsProduction())
        {
            app.MapOpenApi();
        }

        app.UseExceptionHandler();
        app.UseHttpsRedirection();
        app.UseCors();

        app.MapControllers();

        app.MapGrpcService<GDeviceService>();

        app.MapFallback("{*path}", ExceptionFilter.NotFound);
        app.Run();
    }
}
