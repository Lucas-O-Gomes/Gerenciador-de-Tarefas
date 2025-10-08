using System;
using System.Collections.Generic;

class GerenciadorDeTarefas
{
    static void Main()
    {

        List<string> tarefas = new List<string>();
        int opcao;

        do
        {

            Console.Clear();
            Console.WriteLine("GERENCIADOR DE TAREFAS");
            Console.WriteLine("********");
            Console.WriteLine($"\nTotal de Tarefas: {tarefas.Count}");
            Console.WriteLine("(1) - Adicionar Tarefa");
            Console.WriteLine("(2) - Listar Tarefas");
            Console.WriteLine("(3) - Remover Tarefa");
            Console.WriteLine("(4) - SAIR");
            Console.Write("Escolha uma opção: ");


            while (!int.TryParse(Console.ReadLine(), out opcao) || opcao < 1 || opcao > 4)
            {
                Console.WriteLine("Opção inválida. Escolha uma opção de 1 ao 4.");
                Console.Write("Escolha uma opção: ");
            }


            switch (opcao)
            {
                case 1:
                    AdicionarTarefa(tarefas);
                    break;
                case 2:
                    ListarTarefas(tarefas);
                    break;
                case 3:
                    RemoverTarefa(tarefas);
                    break;
                case 4:
                    Console.WriteLine("Saindo...");
                    break;
            }
            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine("Pressione alguma tecla para continuar...");
            Console.WriteLine("----------------------------------------");
            Console.ReadKey();
        } while (opcao != 4);
    }


    static void AdicionarTarefa(List<string> tarefas)
    {
        Console.Clear();
        Console.Write("Digite o nome da tarefa: ");
        string tarefa = Console.ReadLine();


        if (tarefas.Contains(tarefa))
        {
            Console.WriteLine(" Essa tarefa já existe. Não pode ser repetida.");
        }
        else
        {
            tarefas.Add(tarefa);
            Console.WriteLine("Tarefa adicionada com sucesso!");
        }
    }


    static void ListarTarefas(List<string> tarefas)
    {
        Console.Clear();
        if (tarefas.Count == 0)
        {
            Console.WriteLine("Nenhuma tarefa cadastrada.");
        }
        else
        {
            Console.WriteLine("Tarefas cadastradas:");
            for (int i = 0; i < tarefas.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {tarefas[i]}");
            }
        }
    }


    static void RemoverTarefa(List<string> tarefas)
    {
        Console.Clear();
        if (tarefas.Count == 0)
        {
            Console.WriteLine("Nenhum tarefa achado.");
            return;
        }

        ListarTarefas(tarefas);
        Console.Write("Mi fale oq vc deseja remover: ");
        int numeroTarefa;


        while (!int.TryParse(Console.ReadLine(), out numeroTarefa) || numeroTarefa < 1 || numeroTarefa > tarefas.Count)
        {
            Console.WriteLine("Número inválido. Escolha um número entre 1 e " + tarefas.Count);
            Console.Write("Digite o número da tarefa que deseja remover: ");
        }


        tarefas.RemoveAt(numeroTarefa - 1);
        Console.WriteLine("Tarefa removida com sucesso!");
    }
}