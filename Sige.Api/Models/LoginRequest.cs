<<<<<<< HEAD
﻿namespace SIGE.Api.Models;

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
=======
﻿using System.ComponentModel.DataAnnotations;

namespace SIGE.Api.Models;

public class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}
>>>>>>> origin/main
