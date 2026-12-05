using System;

public class AtividadeRespiracao : Atividade
{
    public AtividadeRespiracao() : base(
        "Respiração",
        "Esta atividade ajudará você a relaxar, " +
        "inspirando e expirando lentamente. " +
        "Limpe sua mente e concentre-se na sua respiração.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        DateTime horaFinal =
            DateTime.Now.AddSeconds(GetDuracao());

        while (DateTime.Now < horaFinal)
        {
            Console.WriteLine();
            Console.Write("Inspire... ");

            int tempoInspiracao = Math.Min(
                4, GetTempoRestante(horaFinal)
            );

            ExibirContagemRegressiva(tempoInspiracao);

            if (DateTime.Now >= horaFinal)
            {
                break;
            }

            Console.WriteLine();
            Console.Write("Expire... ");

            int tempoExpiracao = Math.Min(
                6, GetTempoRestante(horaFinal)
            );

            ExibirContagemRegressiva(tempoExpiracao);

            Console.WriteLine();
        }

        ExibirMensagemFinal();
    }
}