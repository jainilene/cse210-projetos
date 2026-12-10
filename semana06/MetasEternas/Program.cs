using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static bool _sair = false;
    static int _pontuacao = 0;
    static List<Meta> _metas = new List<Meta>();
    static string _arquivo = "metas.txt";

    static void Main(string[] args)
    {
        Console.WriteLine("Olá, Mundo! Este é o Projeto MetasEternas.");

        while (!_sair)
        {
            MostrarPontuacao();
            MostrarMenu();
            int opcao = LerOpcaoMenu();
            ExecutarOpcao(opcao);
        }
    }

    static void MostrarPontuacao()
    {
        Console.WriteLine();
        Console.WriteLine("Pontuação: " + _pontuacao);
    }

    static void MostrarMenu()
    {
        Console.WriteLine("Opções do Menu: ");
        Console.WriteLine("1. Criar Nova Meta");
        Console.WriteLine("2. Listar Metas");
        Console.WriteLine("3. Salvar Metas");
        Console.WriteLine("4. Carregar Metas");
        Console.WriteLine("5. Registrar Evento");
        Console.WriteLine("6. Sair");
    }

    static int LerOpcaoMenu()
    {
        Console.Write("Selecione uma opção do menu: ");
        string opcaoS = Console.ReadLine();
        int opcao = int.Parse(opcaoS);
        return opcao;
    }

    static void ExecutarOpcao(int opcao)
    {
        if (opcao == 1)
        {
            CriarMeta();
        }
        else if (opcao == 2)
        {
            ListarMetas();
        }
        else if (opcao == 3)
        {
            SalvarMetas();
        }
        else if (opcao == 4)
        {
            CarregarMetas();
        }
        else if (opcao == 5)
        {
            RegistrarEvento();
        }
        else if (opcao == 6)
        {
            _sair = true;
        }
        else
        {
            Console.WriteLine("Opção inválida.");
        }
    }

    static void CriarMeta()
    {
        Console.WriteLine("Tipos de metas:");
        Console.WriteLine("1. Meta Simples");
        Console.WriteLine("2. Meta Eterna");
        Console.WriteLine("3. Meta Lista");

        Console.Write("Informe o tipo da meta: ");
        int tipo = int.Parse(Console.ReadLine());

        if (tipo < 1 || tipo > 3)
        {
            Console.WriteLine("Tipo de meta inválido.");
            return;
        }

        Console.Write("Nome da meta: ");
        string nome = Console.ReadLine();

        Console.Write("Descrição da meta: ");
        string descricao = Console.ReadLine();

        Console.Write("Quantidade de pontos: ");
        int pontos = int.Parse(Console.ReadLine());

        if (tipo == 1)
        {
            MetaSimples meta = new MetaSimples(
                nome, descricao, pontos);

            _metas.Add(meta);
        }
        else if (tipo == 2)
        {
            MetaEterna meta = new MetaEterna(
                nome, descricao, pontos);

            _metas.Add(meta);
        }
        else if (tipo == 3)
        {
            Console.Write("Quantas vezes deve ser realizada? ");
            int quantidade = int.Parse(Console.ReadLine());

            Console.Write("Qual a pontuação de bônus? ");
            int bonus = int.Parse(Console.ReadLine());

            MetaLista meta = new MetaLista(
                nome, descricao, pontos, quantidade, bonus);

            _metas.Add(meta);
        }

        Console.WriteLine("Meta criada com sucesso!");
    }

    static void ListarMetas()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        Console.WriteLine("Metas cadastradas:");

        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_metas[i].ExibirDetalhes()}");
        }
    }

    static void SalvarMetas()
    {
        using (StreamWriter escritor = new StreamWriter(_arquivo))
        {
            escritor.WriteLine(_pontuacao);

            foreach (Meta meta in _metas)
            {
                escritor.WriteLine(meta.GetRepresentacao());
            }
        }

        Console.WriteLine("Metas salvas com sucesso!");
    }

    static void CarregarMetas()
    {
        if (!File.Exists(_arquivo))
        {
            Console.WriteLine("Arquivo de metas não encontrado.");
            return;
        }

        string[] linhas = File.ReadAllLines(_arquivo);

        if (linhas.Length == 0)
        {
            Console.WriteLine("O arquivo está vazio.");
            return;
        }

        _metas.Clear();

        _pontuacao = int.Parse(linhas[0]);

        for (int i = 1; i < linhas.Length; i++)
        {
            string[] partes = linhas[i].Split(':', 2);

            string tipo = partes[0];
            string[] dados = partes[1].Split('|');

            string nome = dados[0];
            string descricao = dados[1];
            int pontos = int.Parse(dados[2]);

            if (tipo == "MetaSimples")
            {
                bool completa = bool.Parse(dados[3]);

                MetaSimples meta = new MetaSimples(
                    nome, descricao, pontos, completa);

                _metas.Add(meta);
            }
            else if (tipo == "MetaEterna")
            {
                MetaEterna meta = new MetaEterna(
                    nome, descricao, pontos);

                _metas.Add(meta);
            }
            else if (tipo == "MetaLista")
            {
                int quantidade = int.Parse(dados[3]);
                int bonus = int.Parse(dados[4]);
                int realizada = int.Parse(dados[5]);

                MetaLista meta = new MetaLista(
                    nome, descricao, pontos,
                    quantidade, bonus, realizada);

                _metas.Add(meta);
            }
        }

        Console.WriteLine("Metas carregadas com sucesso!");
    }

    static void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        ListarMetas();

        Console.Write("Qual meta você realizou? ");
        int numero = int.Parse(Console.ReadLine());

        if (numero < 1 || numero > _metas.Count)
        {
            Console.WriteLine("Meta inválida.");
            return;
        }

        Meta meta = _metas[numero - 1];

        if (meta.EstaCompleta())
        {
            Console.WriteLine("Esta meta já foi concluída.");
            return;
        }

        int pontos = meta.RegistrarEvento();

        _pontuacao += pontos;

        Console.WriteLine($"Parabéns! Você ganhou {pontos} pontos.");
        Console.WriteLine($"Pontuação total: {_pontuacao}");
    }
}