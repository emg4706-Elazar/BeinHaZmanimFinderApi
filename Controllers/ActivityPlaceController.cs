using BeinHazmanimFinderAPI.Models;
using Microsoft.AspNetCore.Mvc;
using BeinHazmanimFinderAPI.Services;

namespace BeinHazmanimFinderAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ActivityPlacesController: ControllerBase
{
    private readonly IActivityPlaceService _service;

    public ActivityPlacesController(IActivityPlaceService service)
    {
        _service = service;
    }

    // Get all activityplaces
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActivityPlace>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    // Get activity place by id
    [HttpGet("{id}")]
    public async Task<ActionResult<ActivityPlace>> GetbyIdAsync(int id)
    {
        var place = await _service.GetByIdAsync(id);
        
        if (place == null)
        {
            return NotFound();
        }

        return Ok(place);
    }

    // Create new activity place
    [HttpPost]
    public async Task<ActionResult<ActivityPlace>> CreateAsync(ActivityPlace place)
    {
        await _service.CreateAsync(place);

        return CreatedAtAction(
            nameof(GetbyIdAsync),
            place.Id,
            place);
    }

    // Update bi id
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id,
        [FromBody] ActivityPlace place)
    {
        var existing = await _service.UpdateAsync(id, place);

        if (place == null)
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
