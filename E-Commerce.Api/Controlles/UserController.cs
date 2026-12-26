using E_Commerce.Core.Contracts.ServicesContracts;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Api.Controlles;

[Route("api/[controller]")]
[ApiController]
public class UserController(IAccountService _accountService) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var user = await _accountService.GetUserByIdAsync(id);

        return user is not null ? Ok(user) : NotFound("User not found.");
    }
}
