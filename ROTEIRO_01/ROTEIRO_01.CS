using System;

class Program
{
    static void Main()
    {
        Pessoa pessoa1 = new Pessoa("João", 35, "Gerente");
        Pessoa pessoa2 = new Pessoa("Maria", 28, "Desenvolvedor");
        Pessoa pessoa3 = new Pessoa("Pedro", 20, "Estagiário");
        
        pessoa1.Apresentar();
        pessoa2.Apresentar();
        pessoa3.Apresentar();
        
        Console.WriteLine("\n--- Salários ---");
        pessoa1.InformarSalario();
        pessoa2.InformarSalario();
        pessoa3.InformarSalario();
        
        Console.WriteLine("\n\n=== EXERCÍCIO 02 ===");
        
        Fantasma fantasma1 = new Fantasma("Velocidade", "Blinky", "Vermelho");
        
        Console.WriteLine("Dados do fantasma:");
        fantasma1.GerarFantasma();
        
        Console.WriteLine("\nMovimentos:");
        fantasma1.Mover("esquerda");
        fantasma1.Mover("direita");
        fantasma1.Mover("cima");
    }
}

class Pessoa
{
    public string Nome { get; set; }
    public int Idade { get; set; }
    public string Cargo { get; set; }
    
    public Pessoa(string nome, int idade, string cargo)
    {
        Nome = nome;
        Idade = idade;
        Cargo = cargo;
    }
    
    public void Apresentar()
    {
        Console.WriteLine($"Nome: {Nome}, Idade: {Idade}, Cargo: {Cargo}");
    }
    
    public void InformarSalario()
    {
        string salario = "";
        
        if (Cargo == "Gerente")
        {
            salario = "R$10.000,00";
        }
        else if (Cargo == "Desenvolvedor")
        {
            salario = "R$5.000,00";
        }
        else if (Cargo == "Estagiário")
        {
            salario = "R$100,00";
        }
        else
        {
            salario = "Salário não definido";
        }
        
        Console.WriteLine($"{Nome} - Cargo: {Cargo} - Salário: {salario}");
    }
}
