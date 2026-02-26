using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;

namespace InnoShop.Identity.Infrastructure.Services;

public class ServiceTokenHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var authHeader = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();

        if (AuthenticationHeaderValue.TryParse(authHeader, out var parsed))
        {
            request.Headers.Authorization = parsed;
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
