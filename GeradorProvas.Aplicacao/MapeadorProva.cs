using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

public static class MapeadorProva
{
    public static ProvaDto ParaDto(Prova prova)
    {
        var questoes = prova.Questoes
            .Select((questao, indice) => new QuestaoProvaDto(
                indice + 1,
                questao.Enunciado,
                questao.Alternativas
                    .Select((alternativa, posicao) => new AlternativaDto((char)('A' + posicao), alternativa.Texto))
                    .ToList()))
            .ToList();

        return new ProvaDto(prova.Id, prova.Nome, prova.Disciplina, questoes);
    }
}
