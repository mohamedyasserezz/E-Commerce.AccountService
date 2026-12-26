namespace E_Commerce.Core.Dtos;

public record UserDto(
    Guid Id,
    string Email,
    string Name,
    string Gender);
