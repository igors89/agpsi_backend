using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using agpsi_backend.DTOs;
using agpsi_backend.Services;

namespace agpsi_backend.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AgendamentoController : ControllerBase
{
    private readonly IAgendamentoService _service;

    public AgendamentoController(IAgendamentoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int? pacienteId)
    {
        try
        {
            var agendamentos = await _service.Listar(pacienteId);
            return Ok(new { agendamentos });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AgendamentoRespostaDTO>> Buscar(int id)
    {
        try
        {
            return await _service.Buscar(id);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }

    [HttpGet("pendentes/{pacienteId:int}")]
    public async Task<IActionResult> Pendentes(int pacienteId)
    {
        try
        {
            var agendamentos = await _service.Listar(pacienteId, pendentes: true);
            return Ok(new { agendamentos });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] AgendamentoDTO dto)
    {
        try
        {
            var id = await _service.Criar(dto);
            return CreatedAtAction(nameof(Buscar), new { id }, new { id, mensagem = "Agendamento criado com sucesso!" });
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

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] AgendamentoDTO dto)
    {
        try
        {
            await _service.Atualizar(id, dto);
            return Ok(new { mensagem = "Agendamento atualizado com sucesso!" });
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

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.Deletar(id);
            return Ok(new { mensagem = "Agendamento excluído com sucesso!" });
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
