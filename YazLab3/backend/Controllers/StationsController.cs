using CargoSystem.Dtos;
using CargoSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace CargoSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StationsController : ControllerBase
{
    private readonly IStationService _stationService;

    public StationsController(IStationService stationService)
    {
        _stationService = stationService;
    }

    [HttpGet]
    public async Task<ActionResult<List<StationDto>>> GetAllStations()
    {
        var stations = await _stationService.GetAllStationsAsync();
        return Ok(stations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StationDto>> GetStation(int id)
    {
        var station = await _stationService.GetStationByIdAsync(id);
        if (station == null)
            return NotFound();

        return Ok(station);
    }

    [HttpPost]
    public async Task<ActionResult<StationDto>> CreateStation([FromBody] CreateStationDto dto)
    {
        var station = await _stationService.CreateStationAsync(dto);
        return CreatedAtAction(nameof(GetStation), new { id = station.Id }, station);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStation(int id, [FromBody] CreateStationDto dto)
    {
        try
        {
            await _stationService.UpdateStationAsync(id, dto);
            return Ok();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStation(int id)
    {
        try
        {
            await _stationService.DeleteStationAsync(id);
            return Ok();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
