using InnoShop.Identity.Application.Common.Extensions;
using InnoShop.Identity.Application.DTOs;
using InnoShop.Identity.Domain.Entities;
using InnoShop.Shared.Exceptions;
using Mediator;
using Microsoft.AspNetCore.Identity;

namespace InnoShop.Identity.Application.Features.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler(UserManager<User> userManager) : IQueryHandler<GetUserByIdQuery, UserDto>
{
    public async ValueTask<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user == null)
        {
            throw new NotFoundException("User", request.UserId);
        }

        var roles = await userManager.GetRolesAsync(user);

        return user.ToUserDto(roles);
    }
}
