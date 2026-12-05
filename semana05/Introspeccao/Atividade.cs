using System;
using System.Threading;

public class Atividade
{
    private string _nome;
    private string _descricao;
    private int _duracao;

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    public int GetDuracao()
    {
        return _duracao;
    }

    public void ExibirMensagemInicial()
    {
        Console.Clear();

        Console.WriteLine($"Bem-vindo à atividade de {_nome}.");
        Console.WriteLine();
        Console.WriteLine(_descricao);
        Console.WriteLine();

        Console.Write("Qual a duração da atividade em segundos? ");
        string duracaoString = Console.ReadLine();
        int duracaoInt = int.Parse(duracaoString);
        _duracao = duracaoInt;

        Console.Clear();
        Console.WriteLine("Prepare-se...");
        ExibirAnimacao(3);
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine();
        Console.WriteLine("Muito bem! Você fez um ótimo trabalho!");

        ExibirAnimacao(3);

        Console.WriteLine();
        Console.WriteLine(
            $"Você completou {_duracao} segundos " +
            $"da atividade de {_nome}."
        );

        ExibirAnimacao(3);
    }

    protected void ExibirAnimacao(int segundos)
    {
        string[] simbolos = { "|", "/", "-", "\\" };

        DateTime horaFinal =
            DateTime.Now.AddSeconds(segundos);

        int i = 0;

        while (DateTime.Now < horaFinal)
        {
            Console.Write(simbolos[i]);

            Thread.Sleep(100);

            Console.Write("\b \b");

            i = (i + 1) % simbolos.Length;
        }
    }

    protected void ExibirContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            string numero = i.ToString();

            Console.Write(numero);

            Thread.Sleep(1000);

            foreach (char caractere in numero)
            {
                Console.Write("\b \b");
            }
        }
    }

    protected int GetTempoRestante(DateTime horaFinal)
    {
        return Math.Max(
            0,
            (int)Math.Ceiling(
                (horaFinal - DateTime.Now).TotalSeconds
            )
        );
    }

}