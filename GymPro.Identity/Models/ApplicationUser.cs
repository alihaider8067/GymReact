

using Microsoft.AspNetCore.Identity;
public class ApplicationUser : IdentityUser<Guid>
    {

    public string? Name { get; set; }
    public DateTime JoinDate { get; set; }
    public string? Specialization { get; set; }
    public Guid? TrainerId { get; set; }

}

