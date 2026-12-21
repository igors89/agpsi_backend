using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using agpsi_backend.DTOs;
using agpsi_backend.Services;

namespace agpsi_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AvaliacaoController : ControllerBase
{
    private readonly IAvaliacaoService _service;

    public AvaliacaoController(IAvaliacaoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var reviews = await _service.Listar();

        return Ok(new {reviews});
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] AvaliacaoDTO avaliacaoDTO)
    {
        try
        {
            await _service.Criar(avaliacaoDTO);
            var resposta = new {message = "Avaliacao cadastrada com sucesso", avaliacaoDTO};
            return Ok(resposta);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message); // Erro 400
        }
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] AvaliacaoDTO avaliacaoDTO)
    {
        try
        {
            await _service.Atualizar(id, avaliacaoDTO);
            return Ok(new {mensagem = "Avaliacao atualizada com sucesso!"});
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
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

//https://www.monsterasp.net/
//https://render.com/deploy-docker