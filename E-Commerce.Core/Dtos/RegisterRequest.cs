namespace E_Commerce.Core.Dtos;

public record RegisterRequest(
    string Name,
    string Email,
    string Password,
    GenderOptions Gender
    );

