using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

// Registrado como Singleton: a lista sobrevive entre as requisições.
public class RepositorioQuestoesEmMemoria : IRepositorioQuestoes
{
    private readonly List<Questao> _questoes = new();
    private readonly Lock _trava = new();
    private int _ultimoId;

    // RN05: id inteiro sequencial gerado pelo repositório (1, 2, 3...).
    // O id só é "consumido" em Adicionar, assim uma questão inválida não deixa buraco na sequência.
    public int ObterProximoId()
    {
        lock (_trava)
        {
            return _ultimoId + 1;
        }
    }

    public void Adicionar(Questao questao)
    {
        ArgumentNullException.ThrowIfNull(questao);

        lock (_trava)
        {
            if (questao.Id != _ultimoId + 1)
            {
                throw new InvalidOperationException($"Id {questao.Id} fora da sequência; o próximo id é {_ultimoId + 1}.");
            }

            _questoes.Add(questao);
            _ultimoId = questao.Id;
        }
    }

    public Questao? ObterPorId(int id)
    {
        lock (_trava)
        {
            return _questoes.FirstOrDefault(questao => questao.Id == id);
        }
    }

    public IReadOnlyList<Questao> Listar(string disciplina, string? conteudo)
    {
        lock (_trava)
        {
            var resultado = _questoes
                .Where(questao => string.Equals(questao.Disciplina, disciplina.Trim(), StringComparison.OrdinalIgnoreCase));

            // O conteúdo é opcional: quando informado, restringe a lista.
            if (!string.IsNullOrWhiteSpace(conteudo))
            {
                resultado = resultado
                    .Where(questao => string.Equals(questao.Conteudo, conteudo.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return resultado.ToList();
        }
    }

    public IReadOnlyList<Questao> Filtrar(string disciplina, IReadOnlyList<string> conteudos)
    {
        var conteudosBuscados = new HashSet<string>(
            conteudos.Where(conteudo => !string.IsNullOrWhiteSpace(conteudo)).Select(conteudo => conteudo.Trim()),
            StringComparer.OrdinalIgnoreCase);

        lock (_trava)
        {
            return _questoes
                .Where(questao => string.Equals(questao.Disciplina, disciplina.Trim(), StringComparison.OrdinalIgnoreCase))
                .Where(questao => conteudosBuscados.Contains(questao.Conteudo))
                .ToList();
        }
    }
}
