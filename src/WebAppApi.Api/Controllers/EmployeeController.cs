using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAppApi.Api.Contracts;
using WebAppApi.Application.Abstractions.Services;
using WebAppApi.Application.DTOs.Employees;

namespace WebAppApi.Api.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
[Authorize]
public sealed class EmployeeController(IEmployeeService employeeService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ResponseResult<IEnumerable<EmployeeDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await employeeService.GetAllAsync(pageNumber, pageSize, cancellationToken);

        return Ok(ResponseResult<IEnumerable<EmployeeDto>>.Success(
            result.Data,
            result.Message,
            new
            {
                result.PageNumber,
                result.PageSize,
                result.TotalCount,
                result.TotalPages,
                result.HasNextPage,
                result.HasPreviousPage
            }));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ResponseResult<EmployeeDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseResult<EmployeeDto>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await employeeService.GetByIdAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            return NotFound(ResponseResult<EmployeeDto>.Failure(null, result.Message));
        }

        return Ok(ResponseResult<EmployeeDto>.Success(result.Data, result.Message));
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseResult<EmployeeDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseResult<EmployeeDto>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(
        [FromBody] EmployeeCreateDto employeeCreateDto,
        CancellationToken cancellationToken)
    {
        var result = await employeeService.CreateAsync(employeeCreateDto, cancellationToken);
        if (!result.IsSuccess)
        {
            return BadRequest(ResponseResult<string>.Failure(null, result.Message));
        }

        return Created(string.Empty, ResponseResult<string>.Success(null, result.Message));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ResponseResult<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseResult<string>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseResult<string>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] EmployeeUpdateDto employeeUpdateDto,
        CancellationToken cancellationToken)
    {
        employeeUpdateDto.Id = id;
        var result = await employeeService.UpdateAsync(employeeUpdateDto, cancellationToken);
        if (!result.IsSuccess)
        {
            if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
            {
                return NotFound(ResponseResult<string>.Failure(null, result.Message));
            }
            return BadRequest(ResponseResult<string>.Failure(null, result.Message));
        }

        return Ok(ResponseResult<string>.Success(null, result.Message));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseResult<string>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await employeeService.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
        {
            return NotFound(ResponseResult<string>.Failure(null, result.Message));
        }

        return NoContent();
    }
}