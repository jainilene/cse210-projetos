using System;
/*
    Implementação adicional:
    
    Sorteio de mensagens e perguntas sem repetição.
*/

class Program
{
    static void Main(string[] args)
    {


        AtividadeRespiracao respiracao =
            new AtividadeRespiracao();

        AtividadeReflexao reflexao =
            new AtividadeReflexao();

        AtividadeListagem listagem =
            new AtividadeListagem();

        int totalRespiracao = 0;
        int totalReflexao = 0;
        int totalListagem = 0;

        string opcao = "";

        while (opcao != "5")
        {
            Console.Clear();

            Console.WriteLine("==============================");
            Console.WriteLine("   PROGRAMA DE INTROSPECÇÃO");
            Console.WriteLine("==============================");
            Console.WriteLine();

            Console.WriteLine("Opções do menu:");
            Console.WriteLine("  1. Atividade de Respiração");
            Console.WriteLine("  2. Atividade de Reflexão");
            Console.WriteLine("  3. Atividade de Listagem");
            Console.WriteLine("  4. Consultar Estatísticas");
            Console.WriteLine("  5. Sair");

            Console.WriteLine();
            Console.Write("Selecione uma opção: ");

            opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":

                    respiracao.Executar();
                    totalRespiracao++;

                    break;

                case "2":

                    reflexao.Executar();
                    totalReflexao++;

                    break;

                case "3":

                    listagem.Executar();
                    totalListagem++;

                    break;

                case "4":

                    Console.Clear();

                    Console.WriteLine("ESTATÍSTICAS");
                    Console.WriteLine();

                    Console.WriteLine(
                        $"Respiração: {totalRespiracao}"
                    );

                    Console.WriteLine(
                        $"Reflexão: {totalReflexao}"
                    );

                    Console.WriteLine(
                        $"Listagem: {totalListagem}"
                    );

                    int total = totalRespiracao +
                                totalReflexao +
                                totalListagem;

                    Console.WriteLine();
                    Console.WriteLine(
                        $"Total de atividades: {total}"
                    );

                    Console.WriteLine();
                    Console.WriteLine(
                        "Pressione ENTER para voltar."
                    );

                    Console.ReadLine();

                    break;

                case "5":

                    Console.WriteLine();
                    Console.WriteLine(
                        "Obrigado por utilizar o programa!"
                    );

                    break;

                default:

                    Console.WriteLine(
                        "Opção inválida. Tente novamente."
                    );

                    Console.WriteLine(
                        "Pressione ENTER para continuar."
                    );

                    Console.ReadLine();

                    break;
            }
        }
    }
}