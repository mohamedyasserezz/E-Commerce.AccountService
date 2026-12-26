using E_Commerce.Core.Entities;

namespace E_Commerce.Core.Contracts.RepositoryContracts;

/// <summary>
/// contract to be implemented by UserRepository class, which defines the operations related to user management in the application. 
/// </summary>
public interface IUserRepository
{

    /// <summary>
    /// Adds a new user to the application asynchronously.
    /// </summary>
    /// <param name="user">The user to add. Must not be null. The user's properties should be set to valid values required by the
    /// application.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the added user if the operation
    /// succeeds; otherwise, null.</returns>
    Task<ApplicationUser?> AddUser(ApplicationUser user);

    /// <summary>
    /// Retrieves an application user that matches the specified email address and password.
    /// </summary>
    /// <param name="email">The email address of the user to retrieve. Cannot be null or empty.</param>
    /// <param name="password">The password associated with the user account. Cannot be null or empty.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the matching application user if
    /// found; otherwise, null.</returns>
    Task<ApplicationUser?> GetByEmailAndPassword(string email, string password);


    /// <summary>
    /// Asynchronously retrieves the user associated with the specified unique identifier.
    /// </summary>
    /// <param name="userId">The unique identifier of the user to retrieve.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the user associated with the
    /// specified identifier, or null if no such user exists.</returns>

    Task<ApplicationUser?> GetUserById(Guid userId);

}

