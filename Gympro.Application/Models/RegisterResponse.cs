using System;
using System.Collections.Generic;
using System.Text;

namespace Gympro.Application.Models;

public class RegisterResponse
{
    public Guid? UserId { get; set; }
    public string Email { get; set; }
    public string Token { get; set; }
}
