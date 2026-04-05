using Elastic9Api.Services;

namespace Elastic9Api.Endpoint;

public static class InjestingEndpoint
{
    public static void MapInjestingEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/sort", async (ISortingService svc, string Word) =>
        {
            svc.SortingAlert(Word);
            return Results.Ok();
        });
    }
}