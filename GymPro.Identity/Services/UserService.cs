
using Gympro.Application.Contract.Identity;
using Gympro.Application.Models;
using Microsoft.AspNetCore.Identity;

namespace GymPro.Identity.Services;




public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserDto?> GetById(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        return user == null ? null : await ToDto(user);
    }

    public async Task<List<UserDto>> GetMembers()
        => await ToDtoList(await _userManager.GetUsersInRoleAsync("Member"));

    public async Task<List<UserDto>> GetTrainers()
        => await ToDtoList(await _userManager.GetUsersInRoleAsync("Trainer"));

    public async Task<List<UserDto>> GetMembersByTrainer(Guid trainerId)
    {
        var members = await _userManager.GetUsersInRoleAsync("Member");
        return await ToDtoList(members.Where(m => m.TrainerId == trainerId));
    }

    public async Task<UserDto> CreateTrainer(CreateTrainerRequest request)
    {
        if (await _userManager.FindByEmailAsync(request.Email) != null)
            throw new InvalidOperationException("Ye email pehle se registered hai.");

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.Phone,
            Name = request.Name,
            Specialization = request.Specialization,
            EmailConfirmed = true,
            JoinDate = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "Trainer");
        return await ToDto(user);
    }

    public async Task<bool> AssignTrainer(Guid memberId, Guid trainerId)
    {
        var member = await _userManager.FindByIdAsync(memberId.ToString());
        var trainer = await _userManager.FindByIdAsync(trainerId.ToString());
        if (member == null || trainer == null) return false;

        if (!await _userManager.IsInRoleAsync(member, "Member")) return false;
        if (!await _userManager.IsInRoleAsync(trainer, "Trainer")) return false;

        member.TrainerId = trainerId;
        return (await _userManager.UpdateAsync(member)).Succeeded;
    }

    private async Task<UserDto> ToDto(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.PhoneNumber,
            Role = roles.FirstOrDefault(),
            Specialization = user.Specialization,
            TrainerId = user.TrainerId,
            JoinDate = user.JoinDate
        };
    }

    private async Task<List<UserDto>> ToDtoList(IEnumerable<ApplicationUser> users)
    {
        var list = new List<UserDto>();
        foreach (var u in users) list.Add(await ToDto(u));
        return list;
    }
}