using System;
using System.Collections.Generic;
using System.Text;

namespace Gympro.Application.Models;

public class JwtSetting
{
    public string Key { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public double DurationInMinutes { get; set; } = 60;
}
