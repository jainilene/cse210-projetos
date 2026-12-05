using System;
using System.Collections.Generic;
using System.Threading;

public class AtividadeListagem : Atividade
{
    private int _quantidade;
    private Sorteador _sorteadorMensagens;

    public AtividadeListagem() : base(
        "Listagem",
        "Esta atividade ajudará você a reconhecer as coisas boas da sua vida, listando o máximo de itens que conseguir sobre determinado assunto.")
    {
        List<string> mensagens = new List<string>
        {
            "Quais pessoas você admira?",
            "Quais são suas principais qualidades?",
            "Quem você ajudou nesta semana?",
            "Quando você sentiu o Espírito Santo recentemente?",
            "Quem são seus exemplos de vida?",
            "Quais bênçãos você reconhece em sua vida?"
        };

        _sorteadorMensagens = new Sorteador(mensagens);
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        Console.WriteLine();
        Console.WriteLine(
            "Liste o máximo de respostas para a pergunta:"
        );

        Console.WriteLine();

        string mensagem = _sorteadorMensagens.Sortear();

        Console.WriteLine($"--- {mensagem} ---");

        Console.WriteLine();
        Console.Write("Você pode começar em: ");

        ExibirContagemRegressiva(5);

        Console.WriteLine();

        List<string> respostas = ObterRespostas();

        _quantidade = respostas.Count;

        Console.WriteLine();
        Console.WriteLine(
            $"Você listou {_quantidade} itens!"
        );

        ExibirMensagemFinal();
    }

    private List<string> ObterRespostas()
    {
        List<string> respostas = new List<string>();

        DateTime horaFinal =
            DateTime.Now.AddSeconds(GetDuracao());

        string resposta = "";

        Console.Write("> ");

        while (DateTime.Now < horaFinal)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo tecla = Console.ReadKey(true);

                if (tecla.Key == ConsoleKey.Enter)
                {
                    if (!string.IsNullOrWhiteSpace(resposta))
                    {
                        respostas.Add(resposta.Trim());
                    }

                    resposta = "";

                    Console.WriteLine();
                    Console.Write("> ");
                }
                else if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (resposta.Length > 0)
                    {
                        resposta = resposta.Substring(
                            0, resposta.Length - 1
                        );

                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(tecla.KeyChar))
                {
                    resposta += tecla.KeyChar;

                    Console.Write(tecla.KeyChar);
                }
            }
            else
            {
                Thread.Sleep(50);
            }
        }

        Console.WriteLine();
        Console.WriteLine("Tempo encerrado!");

        return respostas;
    }
}