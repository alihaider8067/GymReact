

using Gympro.Application.Models;

namespace Gympro.Application.Contract.Identity;

public interface IUserService
{
    Task<UserDto?> GetById(Guid id);
    Task<List<UserDto>> GetMembers();
    Task<List<UserDto>> GetTrainers();
    Task<List<UserDto>> GetMembersByTrainer(Guid trainerId);
    Task<UserDto> CreateTrainer(CreateTrainerRequest request);
    Task<bool> AssignTrainer(Guid memberId, Guid trainerId);
}