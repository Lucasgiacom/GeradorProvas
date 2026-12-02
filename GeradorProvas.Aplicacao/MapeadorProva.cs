using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Dominio;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;

// Converte a Prova em ProvaDto. É usado pelos dois serviços de prova, para não repetir a conversão.
public static class MapeadorProva
{
    public static ProvaDto ParaDto(Prova prova)
    {
        var questoes = prova.Questoes
            .Select((questao, indice) => new QuestaoProvaDto(
                indice + 1,
                questao.Enunciado,
                // RN04: alternativas na ordem do cadastro, com letras A, B, C...
                questao.Alternativas
                    .Select((alternativa, posicao) => new AlternativaDto((char)('A' + posicao), alternativa.Texto))
                    .ToList()))
            .ToList();

        return new ProvaDto(prova.Id, prova.Nome, prova.Disciplina, questoes);
    }
}
