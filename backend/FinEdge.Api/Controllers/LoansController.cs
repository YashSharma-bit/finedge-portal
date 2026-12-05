using FinEdge.Api.Application;
using FinEdge.Api.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinEdge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoansController : ControllerBase
{
    private readonly ILoanApplicationService _service;

    public LoansController(ILoanApplicationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LoanResponse>>> List([FromQuery] LoanStatus? status, CancellationToken ct)
    {
        var items = await _service.ListLoansAsync(status, ct);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LoanResponse>> GetById(Guid id, CancellationToken ct)
    {
        var item = await _service.GetLoanAsync(id, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpGet("summary")]
    public async Task<ActionResult<PortfolioSummaryResponse>> Summary(CancellationToken ct)
    {
        var summary = await _service.GetPortfolioSummaryAsync(ct);
        return Ok(summary);
    }

    [HttpPost]
    public async Task<ActionResult<LoanResponse>> Create([FromBody] CreateLoanRequest request, CancellationToken ct)
    {
        var created = await _service.SubmitLoanAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [Authorize(Roles = "Underwriter,Admin")]
    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<LoanResponse>> UpdateStatus(Guid id, [FromBody] UpdateLoanStatusRequest request, CancellationToken ct)
    {
        var updated = await _service.UpdateStatusAsync(id, request, ct);
        return updated is null ? NotFound() : Ok(updated);
    }
}
