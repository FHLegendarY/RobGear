using MediatR;
using RentalSoftware.Application.Auth.Dtos;
using RentalSoftware.Application.Common.Interfaces;
using RentalSoftware.Domain.Exceptions;
using RentalSoftware.Domain.Interfaces;

namespace RentalSoftware.Application.Auth.UpdateDisplayName;

public class UpdateDisplayNameCommandHandler(
    IUserRepository users,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateDisplayNameCommand, UserDto>
{
    public async Task<UserDto> Handle(UpdateDisplayNameCommand request, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException("User not found.");

        user.ChangeDisplayName(request.DisplayName);
        await unitOfWork.SaveChangesAsync(ct);

        return UserDto.FromEntity(user);
    }
}
