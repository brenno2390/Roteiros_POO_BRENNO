public class Item
{
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    
    public Item(string nome, decimal preco)
    {
        Nome = nome;
        Preco = preco;
    }
    
    public void ExibirItem()
    {
        Console.WriteLine($"Item: {Nome} - Preço: R${Preco}");
    }
}

public class Pedido
{
    private Item item; // Composição: Pedido "tem um" Item
    
    public void CriarPedido()
    {
        item = new Item("Notebook", 2500.00m);
        Console.WriteLine("Pedido criado:");
        item.ExibirItem();
    }
}

