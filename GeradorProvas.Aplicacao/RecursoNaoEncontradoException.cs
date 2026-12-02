namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

// RN06: lançada quando a questão ou a prova consultada não existe; o controller responde 404.
public class RecursoNaoEncontradoException : Exception
{
    public RecursoNaoEncontradoException(string mensagem)
        : base(mensagem)
    {
    }
}
