using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Core.Entities
{
    /// <summary>
    /// Defines the ApplicationUser class, which represents a user in the application. which act as a base class for user-related entities and can be extended to include additional properties and functionality as needed.
    /// </summary>
    public class ApplicationUser
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Gender { get; set; } = null!;

    }
}
