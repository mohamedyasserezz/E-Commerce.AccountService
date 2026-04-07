using E_Commerce.Core.Dtos;

namespace E_Commerce.Core.Contracts.ServicesContracts;
/// <summary>
/// contract to be implemented by AccountService class, which defines the operations related to user authentication and registration in the application.
/// </summary>
public interface IAccountService
{

    /// <summary>
    /// Asynchronously registers a new user account using the specified registration details.
    /// </summary>
    /// <param name="request">An object containing the user's registration information, such as username, password, and any additional
    /// required fields. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an AuthResponse indicating the
    /// outcome of the registration, including authentication tokens or error details.</returns>
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);
    /// <summary>
    /// Authenticates a user asynchronously using the provided login credentials and returns an AuthResponse containing status if the login is successful.
    /// </summary>
    /// <param name="request">An object containing the user's login credentials and any additional authentication parameters. Cannot be null.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains an AuthResponse with authentication
    /// details if the login is successful.</returns>
    Task<AuthResponse?> LoginAsync(LoginRequest request);
}

