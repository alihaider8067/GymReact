using Gympro.Application.Features.Membership.Commands.CreateMembership;
using Gympro.Application.Features.Membership.Commands.DeleteMembership;
using Gympro.Application.Features.Membership.Commands.UpdateMembership;
using Gympro.Application.Features.Membership.Queries.GetMembershipById;
using Gympro.Application.Features.Membership.Queries.GetMembershipByList;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GymPro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MembershipController : ControllerBase
{
    private readonly IMediator _mediator;

    public MembershipController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsAdmin => User.IsInRole("Admin");

    //[HttpPost]
    //public async Task<IActionResult> Create([FromBody] CreateMembershipDto dto)
    //{
    //    var result = await _mediator.Send(new CreateMembershipCommand
    //    {
    //        UserId = CurrentUserId,    
    //        Memberdto = dto
    //    });

    //    return result.Success ? Ok(result) : BadRequest(result);
    //}


    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetList()
    {
        var result = await _mediator.Send(new GetMembershipByListCommand());
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetMembershipByIdCommand { Id = id });
        if (result == null) return NotFound();


        if (!IsAdmin && result.UserId != CurrentUserId)
            return Forbid();

        return Ok(result);
    }

    // Admin: update
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMembershipDto dto)
    {
        var result = await _mediator.Send(new UpdateMembershipCommand
        {
            Id = id,
            Updatedto = dto
        });

        return result.Success ? Ok(result) : BadRequest(result);
    }

    // Admin: delete
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeleteMembershipCommand { Id = id });
        return result.Success ? Ok(result) : BadRequest(result);
    }
}