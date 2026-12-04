using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Olá, Mundo! Este é o Projeto Tarefas.");
        Tarefa t1 = new Tarefa("Jainilene", "multiplicação");
        Console.WriteLine(t1.ObterResumo());

        TarefaDeMatematica t2 = new TarefaDeMatematica("Humberto", "Conjuntos", "3", "4-7");
        Console.WriteLine(t2.ObterResumo());
        Console.WriteLine(t2.ObterListaDeTarefas());

        TarefaDeRedacao tr = new TarefaDeRedacao("Diane", "História", "Guerra Mundial");
        Console.WriteLine(tr.ObterResumo());
        Console.WriteLine(tr.ObterInformacoesDaRedacao());

    }
}