using System;

class Program
{
    static void Main()
    {
        // --- Atividade 01 ---

        // 1. Informações pessoais
        string nome, cidade, area, hobbies;
        int idade;

        Console.WriteLine("Digite seu nome:");
        nome = Console.ReadLine();

        Console.WriteLine("Digite sua idade:");
        idade = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Digite a cidade onde mora:");
        cidade = Console.ReadLine();

        Console.WriteLine("Qual é a área da Programação que você mais gosta?");
        area = Console.ReadLine();

        Console.WriteLine("Quais são seus hobbies?");
        hobbies = Console.ReadLine();

        Console.WriteLine($"\nOlá, eu sou o {nome}! Tenho {idade} anos, moro em {cidade}, gosto da área de {area} e tenho os hobbies de: {hobbies}.");
        Console.WriteLine("-----------------------------------------------------");

        // 2. Conversão de Letra
        Console.WriteLine("\nDigite uma letra:");
        char letra = Convert.ToChar(Console.ReadLine());
        Console.WriteLine($"Você digitou a letra: {letra}");
        Console.WriteLine("-----------------------------------------------------");

        // 3. Soma de dois números inteiros
        int num1, num2, soma;

        Console.WriteLine("\nDigite o primeiro número inteiro:");
        num1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Digite o segundo número inteiro:");
        num2 = Convert.ToInt32(Console.ReadLine());

        soma = num1 + num2;
        Console.WriteLine($"A soma de {num1} + {num2} = {soma}");
    }
}

