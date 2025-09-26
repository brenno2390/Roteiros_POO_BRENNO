using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EXERCÍCIO 1: HERANÇA ===");
        
        Animal animal = new Animal();
        animal.nome = "Animal genérico";
        animal.EmitirSom();
        
        Cachorro cachorro = new Cachorro();
        cachorro.nome = "Rex";
        cachorro.EmitirSom();
        
        Console.WriteLine("\n=== EXERCÍCIO 2: COMPOSIÇÃO ===");
        
        Pedido pedido = new Pedido();
        pedido.CriarPedido();
        
        Console.WriteLine("\n=== EXERCÍCIO 3: INTERFACE VEÍCULO ===");
        
        IVeiculo carro = new Carro();
        IVeiculo bicicleta = new Bicicleta();
        
        carro.Mover();
        bicicleta.Mover();
        
        Console.WriteLine("\n=== EXERCÍCIO 4: INTERFACES MÚLTIPLAS ===");
        
        Pato pato = new Pato();
        pato.Voar();
        pato.Nadar();
        
        Aguia aguia = new Aguia();
        aguia.Voar();
        
        Peixe peixe = new Peixe();
        peixe.Nadar();
    }
}

public class Animal
{
    public string nome;
    
    public void EmitirSom()
    {
        Console.WriteLine("Som genérico do animal");
    }
}

public class Cachorro : Animal
{
    public void EmitirSom()
    {
        Console.WriteLine("Au au au!");
    }
}
