namespace E_Commerce.Core.Dtos;

public record AuthResponse(
    Guid? Id,
    string? Name,
    string? Email,
    string? Gender,
    string? Token,
    bool IsSuccess
    );

