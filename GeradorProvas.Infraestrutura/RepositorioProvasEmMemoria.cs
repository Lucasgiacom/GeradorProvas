using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

// Registrado como Singleton: a lista de provas sobrevive entre as requisições.
public class RepositorioProvasEmMemoria : IRepositorioProvas
{
    private readonly List<Prova> _provas = new();
    private readonly Lock _trava = new();
    private int _ultimoId;

    // RN05: id inteiro sequencial gerado pelo repositório (1, 2, 3...).
    // O id só é "consumido" em Adicionar, assim uma prova que não foi gerada não deixa buraco na sequência.
    public int ObterProximoId()
    {
        lock (_trava)
        {
            return _ultimoId + 1;
        }
    }

    public void Adicionar(Prova prova)
    {
        ArgumentNullException.ThrowIfNull(prova);

        lock (_trava)
        {
            if (prova.Id != _ultimoId + 1)
            {
                throw new InvalidOperationException($"Id {prova.Id} fora da sequência; o próximo id é {_ultimoId + 1}.");
            }

            _provas.Add(prova);
            _ultimoId = prova.Id;
        }
    }

    public Prova? ObterPorId(int id)
    {
        lock (_trava)
        {
            return _provas.FirstOrDefault(prova => prova.Id == id);
        }
    }
}
