using InnoShop.Shared.Constants;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InnoShop.Shared.Controllers;

public abstract class BaseApiController : ControllerBase
{
    protected Guid? GetCurrentUserId()
    {
        var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdString, out var userId) ? userId : null;
    }

    protected bool IsOwnerOrAdmin(Guid resourceOwnerId)
    {
        var currentUserId = GetCurrentUserId();
        var isAdmin = User.IsInRole(Roles.Admin);

        return isAdmin || currentUserId == resourceOwnerId;
    }
}