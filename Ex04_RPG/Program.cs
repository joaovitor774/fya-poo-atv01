using System;

class Program
{
    static void Main()
    {
        Personagem p = new Personagem("Arthas", "Guerreiro");

        Console.WriteLine(p);

        p.ReceberDano(50);
        Console.WriteLine("Após dano:");
        Console.WriteLine(p);

        p.Curar(30);
        Console.WriteLine("Após cura:");
        Console.WriteLine(p);

        p.SubirNivel();
        Console.WriteLine("Após subir nível:");
        Console.WriteLine(p);

        p.ReceberDano(1000); // mata
        Console.WriteLine("Após morrer:");
        Console.WriteLine(p);

        p.Curar(50); // não deve funcionar
        Console.WriteLine("Tentou curar morto:");
        Console.WriteLine(p);
    }
}