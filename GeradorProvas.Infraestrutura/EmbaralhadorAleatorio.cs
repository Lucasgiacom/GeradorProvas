using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Infraestrutura;

public class EmbaralhadorAleatorio : IEmbaralhador
{
    private readonly Random _aleatorio;

    public EmbaralhadorAleatorio(Random aleatorio)
    {
        _aleatorio = aleatorio;
    }

    // Devolve uma nova lista embaralhada (Fisher-Yates); a lista original não é alterada.
    public List<Questao> Embaralhar(IReadOnlyList<Questao> questoes)
    {
        var copia = questoes.ToArray();
        _aleatorio.Shuffle(copia);
        return copia.ToList();
    }
}
