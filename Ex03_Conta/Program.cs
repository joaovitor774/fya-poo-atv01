using System;

class Program
{
    static void Main()
    {
        Conta conta = new Conta(1, "João");

        Console.WriteLine(conta);

        conta.Depositar(200);
        Console.WriteLine("Após depósito:");
        Console.WriteLine(conta);

        conta.Sacar(600); // usa limite
        Console.WriteLine("Após saque:");
        Console.WriteLine(conta);

        Console.WriteLine("Saldo Total: " + conta.SaldoTotal);
        Console.WriteLine("Status: " + conta.StatusConta);
    }
}