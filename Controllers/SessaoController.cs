using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using agpsi_backend.DTOs;
using agpsi_backend.Services;

namespace agpsi_backend.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class SessaoController : ControllerBase
{
    private readonly ISessaoService _service;

    public SessaoController(ISessaoService service)
    {
        _service = service;
    }

    [HttpGet("paciente/{pacienteId:int}")]
    public async Task<IActionResult> ListarPorPaciente(int pacienteId)
    {
        try
        {
            var sessoes = await _service.ListarPorPaciente(pacienteId);
            return Ok(new { sessoes });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SessaoRespostaDTO>> Buscar(int id)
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

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] SessaoDTO dto)
    {
        try
        {
            var id = await _service.Criar(dto);
            return CreatedAtAction(nameof(Buscar), new { id }, new { id, mensagem = "Sessão registrada com sucesso!" });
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
            await _service.Arquivar(id);
            return Ok(new { mensagem = "Ficha arquivada. O atendimento continua realizado e não aceita outro registro." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] SessaoDTO dto)
    {
        try
        {
            await _service.Atualizar(id, dto);
            return Ok(new { mensagem = "Registro atualizado com sucesso!" });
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
