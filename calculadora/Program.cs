using System.Net.Http.Headers;

Console.WriteLine("Calculadora Simples em C#");

Console.WriteLine("1. Soma");
Console.WriteLine("2. Subtração");
Console.WriteLine("3. Multiplicação");
Console.WriteLine("4. Divisão");

Console.WriteLine("Escolha uma opção: ");

int opcao = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o primeiro número: ");
double num1 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o segundo número: ");
double num2 = double.Parse(Console.ReadLine());

double resultado = 0;

switch (opcao)

{
    case 1:
        resultado = num1 + num2;
        break;

    case 2:
        resultado = num1 - num2;
        break;

    case 3:
        resultado = num1 * num2;
        break;

    case 4:
        resultado = num1 / num2;
        return;

    default:
        Console.WriteLine("Opção inválida");
        return;

}

Console.WriteLine($"Resultado: {resultado}");
