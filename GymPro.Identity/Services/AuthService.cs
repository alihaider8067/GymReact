using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Gympro.Application.Contract.Identity;
using Gympro.Application.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GymPro.Identity.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtSetting _jwt;

    public AuthService(UserManager<ApplicationUser> userManager, IOptions<JwtSetting> jwtSettings)
    {
        _userManager = userManager;
        _jwt = jwtSettings.Value;
    }

    public async Task<RegisterResponse> Register(RegisterRequest request)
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
            EmailConfirmed = true,
            JoinDate = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "Member");

        var roles = await _userManager.GetRolesAsync(user);
        var jwtSecurityToken = GenerateToken(user, roles);

        return new RegisterResponse
        {
            UserId = user.Id,
            Email = user.Email,
            Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken)
        };
    }

    public async Task<LoginResponse> Login(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedAccessException("Wrong Email and Password.");

        return await CreateResponse(user);
    }

    private async Task<LoginResponse> CreateResponse(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var token = GenerateToken(user, roles);

        return new LoginResponse
        {
            UserId = user.Id,
            Name = user.Name ?? "",
            Email = user.Email,
            Role = roles.FirstOrDefault() ?? "Member",
            Token = new JwtSecurityTokenHandler().WriteToken(token)
        };
    }

    private JwtSecurityToken GenerateToken(ApplicationUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));

        return new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.DurationInMinutes),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
    }
}