using System;

class Program
{
    static void Main()
    {
        Cofre cofre = new Cofre("João", "1234");

        Console.WriteLine(cofre.Abrir("1111"));
        Console.WriteLine(cofre.Abrir("2222"));
        Console.WriteLine(cofre.Abrir("3333"));

        // Deve bloquear aqui
        Console.WriteLine(cofre.Abrir("1234"));

        Console.WriteLine("\n--- Novo Cofre ---");

        cofre = new Cofre("João", "1234");

        Console.WriteLine(cofre.Abrir("1234")); // abre certo
        Console.WriteLine(cofre.AlterarSenha("1234", "9999"));
        Console.WriteLine(cofre.Abrir("9999"));
    }
}