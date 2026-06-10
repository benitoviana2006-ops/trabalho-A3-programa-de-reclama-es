using System;
using System.Collections.Generic;

class Program
{
    static List<string> reclamacoes = new List<string>();
    const string senha = "1234";

    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n=== SISTEMA DE RECLAMAÇÕES ===");
            Console.WriteLine("1 - Adicionar reclamação");
            Console.WriteLine("2 - Ler reclamações");
            Console.WriteLine("3 - Apagar reclamações");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida!");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    AdicionarReclamacao();
                    break;

                case 2:
                    if (VerificarSenha())
                        LerReclamacoes();
                    break;

                case 3:
                    if (VerificarSenha())
                        ApagarReclamacoes();
                    break;

                case 4:
                    Console.WriteLine("Encerrando o programa...");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 4);
    }

    static void AdicionarReclamacao()
    {
        Console.Write("Digite sua reclamação: ");
        string reclamacao = Console.ReadLine();

        reclamacoes.Add(reclamacao);

        Console.WriteLine("Reclamação registrada com sucesso!");
    }

    static bool VerificarSenha()
    {
        Console.Write("Digite a senha: ");
        string tentativa = Console.ReadLine();

        if (tentativa == senha)
        {
            return true;
        }

        Console.WriteLine("Senha incorreta!");
        return false;
    }

    static void LerReclamacoes()
    {
        Console.WriteLine("\n=== RECLAMAÇÕES ===");

        if (reclamacoes.Count == 0)
        {
            Console.WriteLine("Nenhuma reclamação cadastrada.");
            return;
        }

        for (int i = 0; i < reclamacoes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {reclamacoes[i]}");
        }
    }

    static void ApagarReclamacoes()
    {
        reclamacoes.Clear();
        Console.WriteLine("Todas as reclamações foram apagadas!");
    }
}
