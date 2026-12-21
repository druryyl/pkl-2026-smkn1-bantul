using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using RentalMotor.Api.Data;
using RentalMotor.Api.Models;

namespace RentalMotor.Api.Controllers;

[ApiController]
[Route("api/motor")]
public sealed class MotorController(MotorRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var motors = await repository.GetAllAsync(search);
        return Ok(new { success = true, data = motors });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var motor = await repository.GetByIdAsync(id);
        return motor is null
            ? NotFound(new { success = false, message = "Motor tidak ditemukan." })
            : Ok(new { success = true, data = motor });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateMotorRequest request)
    {
        if (!IsValidStatus(request.Status))
            return BadRequest(new { success = false, message = "Status harus Tersedia atau Disewa." });

        try
        {
            if (await repository.NoPolisiExistsAsync(request.NoPolisi.Trim()))
                return Conflict(new { success = false, message = "NoPolisi sudah digunakan." });

            request = Normalize(request);
            var id = await repository.CreateAsync(request);
            var motor = await repository.GetByIdAsync(id);
            return CreatedAtAction(nameof(GetById), new { id }, new { success = true, data = motor });
        }
        catch (SqlException exception) when (exception.Number is 2601 or 2627)
        {
            return Conflict(new { success = false, message = "NoPolisi sudah digunakan." });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMotorRequest request)
    {
        if (!IsValidStatus(request.Status))
            return BadRequest(new { success = false, message = "Status harus Tersedia atau Disewa." });

        try
        {
            if (await repository.GetByIdAsync(id) is null)
                return NotFound(new { success = false, message = "Motor tidak ditemukan." });

            if (await repository.NoPolisiExistsAsync(request.NoPolisi.Trim(), id))
                return Conflict(new { success = false, message = "NoPolisi sudah digunakan motor lain." });

            request = Normalize(request);
            await repository.UpdateAsync(id, request);
            return Ok(new { success = true, data = await repository.GetByIdAsync(id) });
        }
        catch (SqlException exception) when (exception.Number is 2601 or 2627)
        {
            return Conflict(new { success = false, message = "NoPolisi sudah digunakan motor lain." });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await repository.DeleteAsync(id))
            return NotFound(new { success = false, message = "Motor tidak ditemukan." });
        return Ok(new { success = true, message = "Motor berhasil dihapus." });
    }

    private static bool IsValidStatus(string? status) => string.IsNullOrWhiteSpace(status) || status.Trim() is "Tersedia" or "Disewa";

    private static T Normalize<T>(T request) where T : MotorRequest
    {
        request.NoPolisi = request.NoPolisi.Trim();
        request.Merek = request.Merek.Trim();
        request.Tipe = request.Tipe.Trim();
        request.Warna = request.Warna.Trim();
        request.Status = MotorRepository.NormalizeStatus(request.Status);
        return request;
    }
}
