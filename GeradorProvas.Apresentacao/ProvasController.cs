using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;
using Microsoft.AspNetCore.Mvc;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao;

[ApiController]
[Route("provas")]
public class ProvasController : ControllerBase
{
    private readonly ServicoGeradorProva _servicoGerador;
    private readonly ServicoConsultaProva _servicoConsulta;

    public ProvasController(ServicoGeradorProva servicoGerador, ServicoConsultaProva servicoConsulta)
    {
        _servicoGerador = servicoGerador;
        _servicoConsulta = servicoConsulta;
    }

    // RF04 - POST /provas
    [HttpPost]
    public ActionResult<ProvaDto> Gerar(GeracaoProvaDto dados)
    {
        try
        {
            var prova = _servicoGerador.GerarProva(dados);
            return CreatedAtAction(nameof(Obter), new { id = prova.Id }, prova);
        }
        catch (RegraNegocioException ex)
        {
            // RN02: questões insuficientes -> 422
            return UnprocessableEntity(new { mensagem = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    // RF05 - GET /provas/{id}
    [HttpGet("{id:int}")]
    public ActionResult<ProvaDto> Obter(int id)
    {
        try
        {
            return Ok(_servicoConsulta.ObterPorId(id));
        }
        catch (RecursoNaoEncontradoException ex)
        {
            // RN06: prova inexistente -> 404
            return NotFound(new { mensagem = ex.Message });
        }
    }
}
