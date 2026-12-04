using System.Security.Claims;
using Gympro.Application.Features.Payment.Queries.GetPaymentById;
using Gympro.Application.Features.Payment.Queries.GetPaymentByList;
using Gympro.Application.Features.Payment.Queries.GetPaymentByTransactionId;
using Gympro.Application.Features.Payment.Queries.GetPaymentByUserId;

using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymPro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly IMediator _mediator;

    public PaymentController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private bool IsAdmin => User.IsInRole("Admin");

  
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetList()
    {
        var result = await _mediator.Send(new GetPaymentByListCommand());
        return Ok(result);
    }

   
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetPaymentByIdCommand { Id = id });
        if (result == null) return NotFound();

        if (!IsAdmin && result.UserId != CurrentUserId)
            return NotFound();

        return Ok(result);
    }


    [HttpGet("my")]
    public async Task<IActionResult> GetMine()
    {
        var result = await _mediator.Send(new GetPaymentByUserIdCommand { UserId = CurrentUserId });
        return Ok(result);
    }


    [HttpGet("user/{userId:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetByUserId(Guid userId)
    {
        var result = await _mediator.Send(new GetPaymentByUserIdCommand { UserId = userId });
        return Ok(result);
    }

   
    [HttpGet("transaction/{transactionId}")]
    public async Task<IActionResult> GetByTransactionId(string transactionId)
    {
        var result = await _mediator.Send(
            new GetPaymentByTransactionCommand { TransactionId = transactionId });
        if (result == null) return NotFound();

        if (!IsAdmin && result.UserId != CurrentUserId)
            return NotFound();

        return Ok(result);
    }
}