

namespace GymPro.Domain;

public class Plan
{
    public Guid Id { get; set; }
    public string? Name { get; set; }

    public decimal Price { get; set; }
    
    public int DurationDays { get; set; }

    public List<Membership> Memberships { get; set; } = [];
    //public bool IsActive { get; set; }
}
