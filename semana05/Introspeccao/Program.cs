using System;

class Program
{
    static void Main(string[] args)
    {
        /*
         * REQUISITOS ADICIONAIS DE CRIATIVIDADE:
         *
         * 1. Sorteio de mensagens e perguntas sem repetição
         *    até que todos os itens tenham sido utilizados.
         *
         * 2. Contador de atividades realizadas durante
         *    a execução do programa.
         *
         * 3. Validação da duração e das opções do menu.
         *
         * 4. Encerramento automático da atividade de
         *    listagem, mesmo sem pressionar ENTER.
         *
         * 5. Respostas vazias não são contabilizadas.
         */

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