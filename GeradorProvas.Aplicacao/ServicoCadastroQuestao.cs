using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoCadastroQuestao
{
    private readonly IRepositorioQuestoes _repositorio;

    public ServicoCadastroQuestao(IRepositorioQuestoes repositorio)
    {
        _repositorio = repositorio;
    }

    // Apenas cadastra: obtém o próximo id, cria a Questao (que valida RN01) e a adiciona ao repositório.
    public int Cadastrar(CadastroQuestaoDto dados)
    {
        if (dados is null)
        {
            throw new ArgumentException("Os dados da questão são obrigatórios.");
        }

        var alternativas = dados.Alternativas?
            .Select(alternativa => new Alternativa(alternativa?.Texto ?? string.Empty, alternativa?.Correta ?? false));

        var id = _repositorio.ObterProximoId();
        var questao = new Questao(id, dados.Disciplina, dados.Conteudo, dados.Enunciado, alternativas!);

        _repositorio.Adicionar(questao);

        return questao.Id;
    }
}
