using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GymPro.Domain.Enum;

public enum PaymentStatus
{
    [Display(Name = "Pending")]
    Pending = 1,

    [Display(Name = "Success")]
    Success = 2,

    [Display(Name = "Failed ")]

    Failed = 3,
}
