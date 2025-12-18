using CargoSystem.Dtos;
using CargoSystem.Models;
using CargoSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace CargoSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoutesController : ControllerBase
{
    private readonly IRouteService _routeService;

    public RoutesController(IRouteService routeService)
    {
        _routeService = routeService;
    }

    [HttpGet]
    public async Task<ActionResult<List<RouteDto>>> GetAllRoutes()
    {
        var routes = await _routeService.GetAllRoutesAsync();
        return Ok(routes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RouteDto>> GetRoute(int id)
    {
        var route = await _routeService.GetRouteByIdAsync(id);
        if (route == null)
            return NotFound();

        return Ok(route);
    }

    [HttpGet("vehicle/{vehicleId}")]
    public async Task<ActionResult<List<RouteDto>>> GetVehicleRoutes(int vehicleId)
    {
        var routes = await _routeService.GetVehicleRoutesAsync(vehicleId);
        return Ok(routes);
    }

    [HttpPost("plan")]
    public async Task<ActionResult<RouteDto>> PlanRoute([FromBody] PlanRouteRequest request)
    {
        try
        {
            var route = await _routeService.PlanRouteAsync(
                request.VehicleId,
                request.StationIds,
                request.PlannedDate);

            return CreatedAtAction(nameof(GetRoute), new { id = route!.Id }, route);
        }
        catch (KeyNotFoundException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}/status/{status}")]
    public async Task<IActionResult> UpdateRouteStatus(int id, RouteStatus status)
    {
        try
        {
            await _routeService.UpdateRouteStatusAsync(id, status);
            return Ok();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<RouteStatisticsDto>> GetStatistics()
    {
        var stats = await _routeService.GetRoutesStatisticsAsync();
        return Ok(stats);
    }
}
