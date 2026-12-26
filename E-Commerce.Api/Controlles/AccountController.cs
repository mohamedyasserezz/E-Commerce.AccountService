using E_Commerce.Core.Contracts.ServicesContracts;
using E_Commerce.Core.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Api.Controlles;
[Route("api/[controller]")]
[ApiController]
public class AccountController(IAccountService _accountService) : ControllerBase
{
    

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (request == null)
            return BadRequest("Invalid registration request.");
        var response = await _accountService.RegisterAsync(request);
        if (response is null || !response.IsSuccess)
            return BadRequest(response);
        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (request is null)
            return BadRequest("Invalid login request.");
        var response = await _accountService.LoginAsync(request);
        if (response is null || !response.IsSuccess)
            return Unauthorized("Login failed. Invalid email or password.");
        return Ok(response);
    }
}

