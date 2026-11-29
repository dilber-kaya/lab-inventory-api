using LabInventory.Application.DTOs.Chemicals;
using LabInventory.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabInventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChemicalsController : ControllerBase
{
    private readonly IChemicalService _chemicalService;

    public ChemicalsController(IChemicalService chemicalService)
    {
        _chemicalService = chemicalService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateChemicalRequest request)
    {
        try
        {
            var result = await _chemicalService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _chemicalService.GetByIdAsync(id);

        if (result is null)
            return NotFound(new { message = $"Chemical with ID {id} was not found." });

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _chemicalService.GetAllAsync();
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateChemicalRequest request)
    {
        try
        {
            var result = await _chemicalService.UpdateAsync(id, request);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        try
        {
            await _chemicalService.DeactivateAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/reactivate")]
    public async Task<IActionResult> Reactivate(int id)
    {
        try
        {
            await _chemicalService.ReactivateAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _chemicalService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
