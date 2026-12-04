using Gympro.Application.Features.Plan.Commands.CreatePlan;
using Gympro.Application.Features.Plan.Commands.DeletePlan;
using Gympro.Application.Features.Plan.Commands.Updatelan;
using Gympro.Application.Features.Plan.Queries.GetPlanById;
using Gympro.Application.Features.Plan.Queries.GetPlanByList;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymPro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlanController : ControllerBase
{
    private readonly IMediator _mediator;

    public PlanController(IMediator mediator)
    {
        _mediator = mediator;
    }

  
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetList()
    {
        var result = await _mediator.Send(new GetPlanByListCommand());
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetPlanByIdCommand { Id = id });
        if (result == null) return NotFound();
        return Ok(result);
    }

  
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreatePlanDto dto)
    {
        var result = await _mediator.Send(new CreatePlanCommand { createDto = dto });
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // Admin: plan update
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePlanDto dto)
    {
        var result = await _mediator.Send(new UpdatePlanCommand { Id = id, Updatedto = dto });
        return result.Success ? Ok(result) : BadRequest(result);
    }

    // Admin: plan delete
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _mediator.Send(new DeletePlanCommand { Id = id });
        return result.Success ? Ok(result) : BadRequest(result);
    }
}