using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Corrida corrida = new Corrida("10/12/2026", 60, 6);

        Ciclismo ciclismo = new Ciclismo("10/12/2026", 30, 20);

        Natacao natacao = new Natacao("10/12/2026", 40, 30);

        List<Atividade> atividades = new List<Atividade>();

        atividades.Add(corrida);
        atividades.Add(ciclismo);
        atividades.Add(natacao);

        foreach (Atividade atividade in atividades)
        {
            Console.WriteLine(atividade.ObterResumo());
        }
    }
}