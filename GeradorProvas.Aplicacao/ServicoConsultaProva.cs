namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public class ServicoConsultaProva
{
    private readonly IRepositorioProvas _repositorio;

    public ServicoConsultaProva(IRepositorioProvas repositorio)
    {
        _repositorio = repositorio;
    }

    // RF05: devolve a prova guardada, com as mesmas questões e na mesma ordem (não sorteia de novo).
    // RN06: se não existir, lança RecursoNaoEncontradoException (404).
    public ProvaDto ObterPorId(int id)
    {
        var prova = _repositorio.ObterPorId(id)
            ?? throw new RecursoNaoEncontradoException($"Prova {id} não encontrada.");

        return MapeadorProva.ParaDto(prova);
    }
}
