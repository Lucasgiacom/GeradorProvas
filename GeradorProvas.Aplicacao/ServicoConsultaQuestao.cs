using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoConsultaQuestao
{
    private readonly IRepositorioQuestoes _repositorio;

    public ServicoConsultaQuestao(IRepositorioQuestoes repositorio)
    {
        _repositorio = repositorio;
    }

    // Busca uma questão pelo id
    public QuestaoDto ObterPorId(int id)
    {
        var questao = _repositorio.ObterPorId(id)
            ?? throw new RecursoNaoEncontradoException($"Questão {id} não encontrada.");

        return ParaDto(questao);
    }

    // Lista as questões de uma disciplina (o conteúdo é opcional)
    public List<QuestaoDto> Listar(string disciplina, string? conteudo)
    {
        if (string.IsNullOrWhiteSpace(disciplina))
        {
            throw new ArgumentException("A disciplina é obrigatória.");
        }

        return _repositorio.Listar(disciplina, conteudo)
            .Select(ParaDto)
            .ToList();
    }

    private static QuestaoDto ParaDto(Questao questao)
    {
        var alternativas = questao.Alternativas
            .Select((alternativa, posicao) => new AlternativaDto((char)('A' + posicao), alternativa.Texto))
            .ToList();

        var posicaoCorreta = questao.Alternativas
            .Select((alternativa, posicao) => new { alternativa, posicao })
            .First(item => item.alternativa.Correta)
            .posicao;

        return new QuestaoDto(
            questao.Id,
            questao.Disciplina,
            questao.Conteudo,
            questao.Enunciado,
            alternativas,
            (char)('A' + posicaoCorreta));
    }
}
