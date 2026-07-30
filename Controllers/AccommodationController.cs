using Microsoft.AspNetCore.Mvc;
using BeinHazmanimFinderAPI.Models;
using BeinHazmanimFinderAPI.Services;

namespace BeinHazmanimFinderAPI.Controllers;


[ApiController]
[Route("/api/[controller]")]
public class AccommodationsController: ControllerBase
{
    private readonly IAccommodationService _service;

    public AccommodationsController(IAccommodationService service)
    {
        _service = service;
    }

    // Get all accommodations
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Accommodation>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    // Get accommodation by id
    [HttpGet("{id}")]
    public async Task<ActionResult<Accommodation>> GetbyIdAsync(int id)
    {
        var accommodation = await _service.GetByIdAsync(id);

        if (accommodation == null)
        {
            return NotFound();
        }

        return Ok(accommodation);
    }

    // Create new accommodation
    [HttpPost]
    public async Task<ActionResult<Accommodation>> CreateAsync(Accommodation accomodation)
    {
        await _service.CreateAsync(accomodation);

        return CreatedAtAction(
            nameof(GetbyIdAsync),
            accomodation.Id,
            accomodation);
    }

    // Update bi id
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id,
        [FromBody] Accommodation accommodation)
    {
        var existing = await _service.UpdateAsync(id, accommodation);

        if (accommodation == null)
        {
            return NotFound();
        }

        return NoContent();
    }

    // Delete by id
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var success = await _service.DeleteAsync(id);

        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
}