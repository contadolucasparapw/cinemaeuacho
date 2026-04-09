// See https://aka.ms/new-console-template for more information
using cinemaeuacho.models;

public class Classe
{
    static void Main(string[] args)
    {
        Poeples pessoa  = new Poeples("Carlinhos", "caralinhos@gmail.com", "9999999999");
        
        Console.WriteLine(pessoa.getName());
        Console.WriteLine(pessoa.getEmail());
        Console.WriteLine(pessoa.getCpf());
    }
}
