using InnoShop.Identity.Application.DTOs;
using Mediator;

namespace InnoShop.Identity.Application.Features.Users.Queries.GetUserById;

public record GetUserByIdQuery : IQuery<UserDto>
{
    public Guid UserId { get; init; }
}
