using System;
using System.Collections.Generic;
using System.Text;

namespace Gympro.Application.Models;

public class CreateTrainerRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }

    public string? Phone { get; set; }

    public string? Specialization { get; set; }

}
