using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using agpsi_backend.DTOs;
using agpsi_backend.Services;

namespace agpsi_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PacienteController : ControllerBase
{
    private readonly IPacienteService _service;

    public PacienteController(IPacienteService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var pacientes = await _service.Listar();
        return Ok(new {pacientes});
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] PacienteDTO pacienteDTO)
    {
        try
        {
            await _service.Criar(pacienteDTO);
            return Ok(new {message = "Paciente cadastrado com sucesso", pacienteDTO});
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message); // Erro 400
        }
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] PacienteDTO pacienteDTO)
    {
        try
        {
            await _service.Atualizar(id, pacienteDTO);
            return Ok(new {mensagem = "Paciente atualizado com sucesso!"});
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.Deletar(id);
            return Ok("Registro apagado com sucesso!");
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (ConstraintException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }
}
