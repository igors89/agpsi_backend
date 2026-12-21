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

    private readonly IGoogleAgendaService _google;

    public AgendamentoController(IAgendamentoService service, IGoogleAgendaService google)
    {
        _service = service;
        _google = google;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int? pacienteId, [FromQuery] DateOnly? mes)
    {
        try
        {
            if (mes.HasValue && (mes.Value.Year < 2 || mes.Value.Year > 9998))
                return BadRequest(new { mensagem = "Mês inválido." });

            var agendamentos = await _service.Listar(pacienteId, mes: mes);
            return Ok(new { agendamentos, googleConfigurado = _google.Configurado });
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

    [HttpPost("{id:int}/sincronizar")]
    public async Task<IActionResult> Sincronizar(int id)
    {
        if (!_google.Configurado)
            return StatusCode(503, new { mensagem = "O Google Agenda ainda não foi configurado." });

        if (!await _service.Sincronizar(id))
            return StatusCode(503, new { mensagem = "Não foi possível sincronizar. Confira a integração e tente novamente." });

        return Ok(new { mensagem = "Google Agenda atualizado." });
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
