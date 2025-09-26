using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EXERCÍCIO 1: PRODUTO ===");
        
        Produto p = new Produto("Celular", 1500);
        p.ExibirDetalhes();
        p.Preco = -200; // Deve exibir uma mensagem de erro
        p.ExibirDetalhes();
        
        Console.WriteLine("\n=== EXERCÍCIO 2: CARRO ===");
        
        Carro c = new Carro("Ferrari");
        c.Acelerar(50);
        Console.WriteLine($"Velocidade atual: {c.VelocidadeAtual}"); // Deve exibir 50
        c.Frear(30);
        Console.WriteLine($"Velocidade atual: {c.VelocidadeAtual}"); // Deve exibir 20
        c.Frear(50); // Não pode ficar negativo, deve exibir 0
        Console.WriteLine($"Velocidade atual: {c.VelocidadeAtual}");
        
        Console.WriteLine("\n=== EXERCÍCIO 3: ELEVADOR ===");
        
        Elevador e = new Elevador(10); // 10 andares
        e.Subir();
        e.Subir();
        Console.WriteLine($"Andar atual: {e.AndarAtual}"); // Deve exibir 2
        e.Descer();
        Console.WriteLine($"Andar atual: {e.AndarAtual}"); // Deve exibir 1
        e.Descer();
        e.Descer(); // Deve continuar em 0
        Console.WriteLine($"Andar atual: {e.AndarAtual}");
    }
}

class Produto
{
    private string nome;
    private decimal preco;
    
    public string Nome
    {
        get { return nome; }
    }
    
    public decimal Preco
    {
        get { return preco; }
        set 
        { 
            if (value < 0)
            {
                Console.WriteLine("Erro: Preço não pode ser negativo!");
            }
            else
            {
                preco = value;
            }
        }
    }
    
    public Produto(string nome, decimal preco)
    {
        this.nome = nome;
        this.Preco = preco; // Usa a propriedade para validar
    }
    
    public void ExibirDetalhes()
    {
        Console.WriteLine($"Nome: {nome}, Preço: R${preco}");
    }
}
