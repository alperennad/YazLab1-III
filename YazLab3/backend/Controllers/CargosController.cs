using CargoSystem.Dtos;
using CargoSystem.Models;
using CargoSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace CargoSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CargosController : ControllerBase
{
    private readonly ICargoService _cargoService;

    public CargosController(ICargoService cargoService)
    {
        _cargoService = cargoService;
    }

    [HttpGet]
    public async Task<ActionResult<List<CargoDto>>> GetAllCargos()
    {
        var cargos = await _cargoService.GetAllCargosAsync();
        return Ok(cargos);
    }

    [HttpGet("station/{stationId}")]
    public async Task<ActionResult<List<CargoDto>>> GetCargosByStation(int stationId)
    {
        var cargos = await _cargoService.GetCargosByStationAsync(stationId);
        return Ok(cargos);
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<CargoDto>>> GetUserCargos(string userId)
    {
        var cargos = await _cargoService.GetUserCargosAsync(userId);
        return Ok(cargos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CargoDto>> GetCargo(int id)
    {
        var cargo = await _cargoService.GetCargoByIdAsync(id);
        if (cargo == null)
            return NotFound();

        return Ok(cargo);
    }

    [HttpPost]
    public async Task<ActionResult<CargoDto>> CreateCargo([FromBody] CreateCargoDto dto)
    {
        try
        {
            var cargo = await _cargoService.CreateCargoAsync(dto);
            return CreatedAtAction(nameof(GetCargo), new { id = cargo.Id }, cargo);
        }
        catch (KeyNotFoundException)
        {
            return BadRequest("Invalid station ID");
        }
    }

    [HttpPut("{id}/status/{status}")]
    public async Task<IActionResult> UpdateCargoStatus(int id, CargoStatus status)
    {
        try
        {
            await _cargoService.UpdateCargoStatusAsync(id, status);
            return Ok();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCargo(int id)
    {
        try
        {
            await _cargoService.DeleteCargoAsync(id);
            return Ok();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
