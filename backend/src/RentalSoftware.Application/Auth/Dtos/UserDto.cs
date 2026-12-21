using RentalSoftware.Domain.Entities;

namespace RentalSoftware.Application.Auth.Dtos;

public record UserDto(Guid Id, string Email, string Role, DateTime CreatedAt, string? DisplayName = null)
{
    public string? SubscriptionPlan { get; init; }
    public DateTime? SubscriptionExpiresAt { get; init; }

    public static UserDto FromEntity(User user) =>
        new(user.Id, user.Email, user.Role.ToString(), user.CreatedAt, user.DisplayName)
        {
            SubscriptionPlan = user.SubscriptionPlan,
            SubscriptionExpiresAt = user.SubscriptionExpiresAt
        };
}