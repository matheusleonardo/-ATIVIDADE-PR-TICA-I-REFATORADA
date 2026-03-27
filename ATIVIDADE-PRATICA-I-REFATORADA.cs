using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Dictionary<string, (string grupo, double carga, int repeticoes)> exercicios = new Dictionary<string, (string, double, int)>(StringComparer.OrdinalIgnoreCase);

    static void Main()
    {
        int opcao = -1;

        while (opcao != 0)
        {
            Console.WriteLine("--- MENU ---");
            Console.WriteLine("1 - adicionar exercicio");
            Console.WriteLine("2 - listar exercicio");
            Console.WriteLine("3 - buscar exercicio por nome");
            Console.WriteLine("4 - filtrar por grupo muscular");
            Console.WriteLine("5 - calcular carga total");
            Console.WriteLine("6 - mostrar exercicio mais pesado");
            Console.WriteLine("7 - deletar exercicio");
            Console.WriteLine("0 - sair");

            Console.Write("Escolha: ");

            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out opcao))
            {
                Console.WriteLine("informe apenas opcoes validas.");
                continue;
            }

            switch (opcao)
            {
                case 1: Adicionar(); break;
                case 2: Listar(); break;
                case 3: Buscar(); break;
                case 4: Filtrar(); break;
                case 5: CalcularCarga(); break;
                case 6: MaisPesado(); break;
                case 7: Remover(); break;
                case 0: Console.WriteLine("Saindo..."); break;
                default: Console.WriteLine("Escolha inexistente"); break;
            }
        }
    }

    static void Adicionar()
    {
        Console.Write("nome: ");
        string nome = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("nome invalido");
            return;
        }

        Console.Write("grupo muscular: ");
        string grupo = Console.ReadLine();

        Console.Write("carga em (kg): ");
        if (!double.TryParse(Console.ReadLine(), out double carga) || carga < 0)
        {
            Console.WriteLine("carga invalida");
            return;
        }

        Console.Write("quant. de repeticoes: ");
        if (!int.TryParse(Console.ReadLine(), out int reps) || reps < 1)
        {
            Console.WriteLine("repeticoes invalidas");
            return;
        }

        exercicios[nome] = (grupo, carga, reps);

        Console.WriteLine("exercicio cadastrado!");
    }

    static void Listar()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("lista sem nada");
            return;
        }

        foreach (var item in exercicios)
        {
            Console.WriteLine($"{item.Key} - {item.Value.grupo} - {item.Value.carga}kg - {item.Value.repeticoes} repeticoes");
        }
    }

    static void Buscar()
    {
        Console.Write("qual o nome: ");
        string nome = Console.ReadLine();

        if (exercicios.TryGetValue(nome, out var dados))
        {
            Console.WriteLine($"{nome} - {dados.grupo} - {dados.carga}kg - {dados.repeticoes} repeticoes");
        }
        else
        {
            Console.WriteLine("esse exercicio nao existe");
        }
    }

    static void Filtrar()
    {
        Console.Write("grupo muscular: ");
        string grupoBusca = Console.ReadLine();

        bool encontrou = false;

        foreach (var item in exercicios)
        {
            if (item.Value.grupo.Equals(grupoBusca, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(item.Key);
                encontrou = true;
            }
        }

        if (!encontrou)
        {
            Console.WriteLine("nenhum exercicio encontrado");
        }
    }

    static void CalcularCarga()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("lista sem nada");
            return;
        }

        double total = 0;

        foreach (var item in exercicios)
        {
            total += item.Value.carga;
        }

        Console.WriteLine("carga total: " + total + " kg");
    }

    static void MaisPesado()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("lista sem nada");
            return;
        }

        string nomeMaior = "";
        double maiorCarga = -1;

        foreach (var item in exercicios)
        {
            if (item.Value.carga > maiorCarga)
            {
                maiorCarga = item.Value.carga;
                nomeMaior = item.Key;
            }
        }

        Console.WriteLine($"mais pesado: {nomeMaior} - {maiorCarga}kg");
    }

    static void Remover()
    {
        Console.Write("nome do exercicio: ");
        string nome = Console.ReadLine();

        if (exercicios.Remove(nome))
        {
            Console.WriteLine("exercicio removido!");
        }
        else
        {
            Console.WriteLine("exercicio nao foi encontrado");
        }
    }
}