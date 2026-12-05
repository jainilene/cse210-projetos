using System;
using System.Collections.Generic;

public class AtividadeReflexao : Atividade
{
    private Sorteador _sorteadorMensagens;
    private Sorteador _sorteadorPerguntas;

    public AtividadeReflexao() : base(
        "Reflexão",
        "Esta atividade ajudará você a refletir sobre " +
        "momentos em que demonstrou coragem e resiliência. " +
        "Reconheça suas capacidades e como pode utilizá-las " +
        "em outras situações da vida.")
    {
        List<string> mensagens = new List<string>
        {
            "Pense em um momento em que defendeu alguém.",
            "Pense em um desafio difícil que você superou.",
            "Lembre-se de quando ajudou alguém necessitado.",
            "Pense em uma atitude generosa que você teve."
        };

        List<string> perguntas = new List<string>
        {
            "Por que esse momento foi importante?",
            "Você já viveu uma situação semelhante?",
            "O que motivou você a começar?",
            "Como se sentiu ao terminar?",
            "O que contribuiu para o seu sucesso?",
            "Qual foi a melhor parte dessa experiência?",
            "Como pode aplicar esse aprendizado no futuro?",
            "O que descobriu sobre si mesmo?",
            "Como pode preservar essa lembrança?"
        };

        _sorteadorMensagens = new Sorteador(mensagens);
        _sorteadorPerguntas = new Sorteador(perguntas);
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        Console.WriteLine();
        Console.WriteLine("Considere a seguinte situação:");
        Console.WriteLine();

        string mensagem = _sorteadorMensagens.Sortear();

        Console.WriteLine($"--- {mensagem} ---");
        Console.WriteLine();

        Console.WriteLine(
            "Quando estiver preparado, pressione ENTER."
        );

        Console.ReadLine();

        Console.WriteLine(
            "Agora reflita sobre as seguintes perguntas."
        );

        Console.Write("Você pode começar em: ");
        ExibirContagemRegressiva(5);

        Console.Clear();

        DateTime horaFinal =
            DateTime.Now.AddSeconds(GetDuracao());

        while (DateTime.Now < horaFinal)
        {
            string pergunta =
                _sorteadorPerguntas.Sortear();

            Console.Write($"> {pergunta} ");

            int tempo = Math.Min(
                8, GetTempoRestante(horaFinal)
            );

            ExibirAnimacao(tempo);

            Console.WriteLine();
        }

        ExibirMensagemFinal();
    }
}