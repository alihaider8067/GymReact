using System.ComponentModel.DataAnnotations;

namespace GymPro.Domain.Enum;

public enum MembershipStatus
{
    [Display(Name = "Pending")]
    Pending = 1,

    [Display(Name = "Active")]
    Active = 2,

    [Display(Name = "Expired")]   
    Expired = 3
}