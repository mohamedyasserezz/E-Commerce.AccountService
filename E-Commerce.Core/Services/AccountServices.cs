using E_Commerce.Core.Contracts.RepositoryContracts;
using E_Commerce.Core.Contracts.ServicesContracts;
using E_Commerce.Core.Dtos;
using E_Commerce.Core.Entities;

namespace E_Commerce.Core.Services
{
    /// <summary>
    /// service class responsible for handling user authentication and registration logic in the application. 
    /// It implements the IAccountService interface, which defines the contract for account-related operations.
    /// The AccountService class interacts with the IUserRepository to perform data access operations related to user management,
    /// such as retrieving user information based on email and password during login. The service methods are designed to be asynchronous, 
    /// allowing for efficient handling of authentication and registration processes without blocking the main thread.
    /// </summary>
    /// <param name="_userRepository"></param>
    internal class AccountService(IUserRepository _userRepository) : IAccountService
    {
        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Email = request.Email,
                Password = request.Password,
                Gender = request.Gender.ToString(),
            };
           var addedUser = await _userRepository.AddUser(user);

            if (addedUser == null) 
                return null;

            var token = "token";

            var response = new AuthResponse(
                addedUser.Id,
                addedUser.Name,
                addedUser.Email,
                addedUser.Gender,
                token,
                IsSuccess: true
                );
                return response;
            
        }
        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            if (await _userRepository.GetByEmailAndPassword(request.Email, request.Password) is { } user)
            {
                var token = "token";
                var response = new AuthResponse(
                    user.Id,
                    user.Name,
                    user.Email,
                    user.Gender,
                    token,
                   IsSuccess: true
                    );
                return response;
            }
            return null;
        }

        public async Task<UserDto?> GetUserByIdAsync(Guid userId)
        {
            var user = await _userRepository.GetUserById(userId);

            if (user == null)
                return null;

            return new UserDto(user.Id, user.Email, user.Name, user.Gender);
        }
    }
}
