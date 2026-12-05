using Zyn.API.DTO.Devices;
using Zyn.Infra.Database.Entities;
using Zyn.Infra.Service;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/devices")]
public class DeviceController(DeviceService deviceService) : ControllerBase
{
    private const int MaxAlias = 100;

    [HttpGet()]
    public async Task<ActionResult<List<DeviceResponse>>> GetDevices()
    {
        List<Device> devices = await deviceService.GetDevices();
        return Ok(devices.Select(DeviceResponse.From).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DeviceResponse>> GetDevice(Guid id)
    {
        Device? device = await deviceService.GetById(id);
        return device == null ? NotFound() : Ok(DeviceResponse.From(device));
    }

    [HttpPatch("{id:guid}")]
    public async Task<ActionResult<DeviceResponse>> UpdateDevice(Guid id, [FromBody] UpdateDeviceRequest request)
    {
        string alias = (request.Alias ?? "").Trim();
        if (alias.Length > MaxAlias)
        {
            return BadRequest($"alias must be at most {MaxAlias} characters");
        }
        Device? device = await deviceService.SetAlias(id, alias);
        return device == null ? NotFound() : Ok(DeviceResponse.From(device));
    }

    [HttpGet("{id:guid}/processes")]
    public async Task<ActionResult<List<ProcessResponse>>> GetProcesses(Guid id)
    {
        Device? device = await deviceService.GetById(id);
        return device == null ? NotFound() : Ok(ProcessResponse.FromJson(device.Processes));
    }
}
