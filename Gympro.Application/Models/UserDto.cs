using System;
using System.Collections.Generic;
using System.Text;

namespace Gympro.Application.Models;

public class UserDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }

    public string? Phone { get; set; }

    public string? Specialization { get; set; }
    public Guid? TrainerId { get; set; } 
    public DateTime JoinDate { get; set; }


}
