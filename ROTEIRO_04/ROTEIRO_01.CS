using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== EXERCÍCIO 1: POLIMORFISMO - SISTEMA DE PAGAMENTO ===");

        List<Pagamento> pagamentos = new List<Pagamento>();
        
        pagamentos.Add(new CartaoCredito());
        pagamentos.Add(new BoletoBancario());
        pagamentos.Add(new Pix());

        foreach (Pagamento pagamento in pagamentos)
        {
            pagamento.ProcessarPagamento();
        }
        
        Console.WriteLine("\n=== EXERCÍCIO 2: CLASSES ABSTRATAS - FUNCIONÁRIOS ===");

        Gerente gerente = new Gerente();
        gerente.Nome = "João";
        
        Programador programador = new Programador();
        programador.Nome = "Maria";
        
        Console.WriteLine($"Gerente {gerente.Nome}: R${gerente.CalcularSalario()}");
        Console.WriteLine($"Programador {programador.Nome}: R${programador.CalcularSalario()}");
    }
}

public class Pagamento
{
    public virtual void ProcessarPagamento()
    {
        Console.WriteLine("Processando pagamento genérico");
    }
}
public class CartaoCredito : Pagamento
{
    public override void ProcessarPagamento()
    {
        Console.WriteLine("Processando pagamento via Cartão de Crédito");
    }
}

public class BoletoBancario : Pagamento
{
    public override void ProcessarPagamento()
    {
        Console.WriteLine("Processando pagamento via Boleto Bancário");
    }
}

public class Pix : Pagamento
{
    public override void ProcessarPagamento()
    {
        Console.WriteLine("Processando pagamento via Pix");
    }
}
