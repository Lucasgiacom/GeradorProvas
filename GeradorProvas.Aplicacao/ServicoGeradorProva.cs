using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoGeradorProva
{
    private readonly IRepositorioQuestoes _repositorioQuestoes;
    private readonly IRepositorioProvas _repositorioProvas;
    private readonly IEmbaralhador _embaralhador;

    public ServicoGeradorProva(
        IRepositorioQuestoes repositorioQuestoes,
        IRepositorioProvas repositorioProvas,
        IEmbaralhador embaralhador)
    {
        _repositorioQuestoes = repositorioQuestoes;
        _repositorioProvas = repositorioProvas;
        _embaralhador = embaralhador;
    }

    // Gera a prova sorteando questões da disciplina e dos conteúdos pedidos
    public ProvaDto GerarProva(GeracaoProvaDto dados)
    {
        ValidarDados(dados);

        var filtradas = _repositorioQuestoes.Filtrar(dados.Disciplina, dados.Conteudos);

        // não tem questões suficientes para a prova
        if (filtradas.Count < dados.NumeroQuestoes)
        {
            throw new RegraNegocioException(
                $"Não há questões suficientes para gerar a prova. Solicitadas: {dados.NumeroQuestoes}; disponíveis no filtro: {filtradas.Count}.");
        }

        // embaralha e pega as N primeiras
        var sorteadas = _embaralhador.Embaralhar(filtradas).Take(dados.NumeroQuestoes);

        var id = _repositorioProvas.ObterProximoId();
        var prova = new Prova(id, dados.Nome, dados.Disciplina, sorteadas);

        _repositorioProvas.Adicionar(prova);

        return MapeadorProva.ParaDto(prova);
    }

    private static void ValidarDados(GeracaoProvaDto dados)
    {
        if (dados is null)
        {
            throw new ArgumentException("Os dados da prova são obrigatórios.");
        }

        if (string.IsNullOrWhiteSpace(dados.Nome))
        {
            throw new ArgumentException("O nome da prova é obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(dados.Disciplina))
        {
            throw new ArgumentException("A disciplina é obrigatória.");
        }

        if (dados.Conteudos is null || !dados.Conteudos.Any(conteudo => !string.IsNullOrWhiteSpace(conteudo)))
        {
            throw new ArgumentException("Informe pelo menos um conteúdo.");
        }

        if (dados.NumeroQuestoes <= 0)
        {
            throw new ArgumentException("O número de questões deve ser maior que zero.");
        }
    }
}
