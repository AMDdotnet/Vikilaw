using Microsoft.AspNetCore.Components.Authorization;
using Vikilaw.Application.Common.Exceptions;
using Vikilaw.Application.Documents.Queries;

namespace Vikilaw.Web.Endpoints;

internal static class DocumentEndpoints
{
    public static IEndpointConventionBuilder MapDocumentEndpoints(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet("/documents/{documentId:guid}/download", DownloadAsync)
            .RequireAuthorization();

    private static async Task<IResult> DownloadAsync(
        Guid documentId,
        HttpContext httpContext,
        AuthenticationStateProvider authenticationStateProvider,
        GetDocumentDownloadQueryHandler getDownload,
        CancellationToken cancellationToken)
    {
        // Outside a Razor component scope the provider has no state until it is supplied,
        // and ICurrentLawyer depends on it.
        ((IHostEnvironmentAuthenticationStateProvider)authenticationStateProvider)
            .SetAuthenticationState(Task.FromResult(new AuthenticationState(httpContext.User)));

        try
        {
            var download = await getDownload.HandleAsync(
                new GetDocumentDownloadQuery(documentId),
                cancellationToken);

            if (download is null)
            {
                return Results.NotFound();
            }

            httpContext.Response.Headers.XContentTypeOptions = "nosniff";
            httpContext.Response.Headers.CacheControl = "private, no-store";

            // A file name makes the response an attachment; Results.File disposes the stream.
            return Results.File(download.Content, download.ContentType, download.FileName);
        }
        catch (FileStorageException)
        {
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }
}
