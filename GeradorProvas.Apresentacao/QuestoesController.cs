using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Microsoft.AspNetCore.Mvc;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao;

[ApiController]
[Route("questoes")]
public class QuestoesController : ControllerBase
{
    private readonly ServicoCadastroQuestao _servicoCadastro;
    private readonly ServicoConsultaQuestao _servicoConsulta;

    public QuestoesController(ServicoCadastroQuestao servicoCadastro, ServicoConsultaQuestao servicoConsulta)
    {
        _servicoCadastro = servicoCadastro;
        _servicoConsulta = servicoConsulta;
    }

    // POST /questoes - cadastra uma questão
    [HttpPost]
    public ActionResult Cadastrar(CadastroQuestaoDto dados)
    {
        try
        {
            var id = _servicoCadastro.Cadastrar(dados);
            return CreatedAtAction(nameof(Obter), new { id }, new { id });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    // GET /questoes/{id} - busca uma questão pelo id
    [HttpGet("{id:int}")]
    public ActionResult<QuestaoDto> Obter(int id)
    {
        try
        {
            return Ok(_servicoConsulta.ObterPorId(id));
        }
        catch (RecursoNaoEncontradoException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
    }

    // GET /questoes?disciplina=...&conteudo=... - lista as questões
    [HttpGet]
    public ActionResult<List<QuestaoDto>> Listar([FromQuery] string disciplina, [FromQuery] string? conteudo)
    {
        try
        {
            return Ok(_servicoConsulta.Listar(disciplina, conteudo));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}
