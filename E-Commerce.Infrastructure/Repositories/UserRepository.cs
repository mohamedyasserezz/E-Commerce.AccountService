using Dapper;
using E_Commerce.Core.Contracts.RepositoryContracts;
using E_Commerce.Core.Dtos;
using E_Commerce.Core.Entities;
using E_Commerce.Infrastructure.DbContext;

namespace E_Commerce.Infrastructure.Repositories;

internal class UserRepository(DapperDbContext _context) : IUserRepository
{
    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {

        var userId = Guid.NewGuid();

        var insertStatement = "INSERT INTO public.\"Users\" (\"Id\", \"Email\", \"Password\", \"Name\", \"Gender\") VALUES (@Id, @Email, @Password, @Name, @Gender)";

        var numberOfRowsAffected = await _context.Connection.ExecuteAsync(insertStatement, user);

        if (numberOfRowsAffected > 0)
            return user;
        else
            return null;

    }

    public async Task<ApplicationUser?> GetByEmailAndPassword(string email, string password)
    {

        var selectStatement = "SELECT * FROM public.\"Users\" WHERE \"Email\" = @Email AND \"Password\" = @Password";

        var user = await _context.Connection.QueryFirstOrDefaultAsync<ApplicationUser>(selectStatement, new { Email = email, Password = password });

        if (user is not null)
            return user;
        else
            return null;
    }

    public async Task<ApplicationUser?> GetUserById(Guid userId)
    {
        var selectStatement = "SELECT * FROM public.\"Users\" WHERE \"Id\" = @UserId";

        var parameters = new { UserId = userId };


        using var connection = _context.Connection;

        return await connection.QueryFirstOrDefaultAsync<ApplicationUser>(selectStatement, parameters);

       
    }
}
