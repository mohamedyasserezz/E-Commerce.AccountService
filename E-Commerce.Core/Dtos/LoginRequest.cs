using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Core.Dtos;

public record LoginRequest(
    string Email,
    string Password
    );

