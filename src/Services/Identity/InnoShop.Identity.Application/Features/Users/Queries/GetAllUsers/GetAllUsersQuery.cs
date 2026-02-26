using InnoShop.Identity.Application.DTOs;
using InnoShop.Shared.Models;
using Mediator;

namespace InnoShop.Identity.Application.Features.Users.Queries.GetAllUsers;

public record GetAllUsersQuery : IQuery<PagedResult<UserDto>>
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
    public bool? IsActive { get; init; }
}
