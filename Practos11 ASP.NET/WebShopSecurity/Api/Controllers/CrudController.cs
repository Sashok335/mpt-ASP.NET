using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using WebShopApi.Security;
using Microsoft.AspNetCore.Mvc;
using WebShopApi.Services;

namespace WebShopApi.Controllers;

public abstract class CrudController<TRead, TCreate, TUpdate, TPatch>(
    IService<TRead, TCreate, TUpdate, TPatch> service) : ServiceController
{
    [Authorize(Policy = Policies.AdminOnly)]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public virtual async Task<ActionResult<IReadOnlyList<TRead>>> GetAll(
        int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await service.GetAllAsync(page, pageSize, cancellationToken);
        if (!result.IsSuccess)
            return Failure(result.Error!);

        Response.Headers["X-Total-Count"] = result.Value!.TotalCount.ToString(CultureInfo.InvariantCulture);
        return Ok(result.Value.Items);
    }

    [Authorize(Policy = Policies.AdminOnly)]
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public virtual async Task<ActionResult<TRead>> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(id, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Failure(result.Error!);
    }

    [Authorize(Policy = Policies.AdminOnly)]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TRead>> Create(TCreate dto, CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(dto, cancellationToken);
        if (!result.IsSuccess)
            return Failure(result.Error!);

        return CreatedAtAction(nameof(GetById), new { id = GetCreatedId(result.Value!) }, result.Value);
    }

    protected abstract int GetCreatedId(TRead dto);

    [Authorize(Policy = Policies.AdminOnly)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, TUpdate dto, CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(id, dto, cancellationToken);
        return result.IsSuccess ? NoContent() : Failure(result.Error!);
    }

    [Authorize(Policy = Policies.AdminOnly)]
    [HttpPatch("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Patch(int id, TPatch dto, CancellationToken cancellationToken)
    {
        var result = await service.PatchAsync(id, dto, cancellationToken);
        return result.IsSuccess ? NoContent() : Failure(result.Error!);
    }

    [Authorize(Policy = Policies.AdminOnly)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await service.DeleteAsync(id, cancellationToken);
        return result.IsSuccess ? NoContent() : Failure(result.Error!);
    }
}
