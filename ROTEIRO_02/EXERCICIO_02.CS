
class Carro
{
    private string modelo;
    private int velocidadeAtual;
    
    public string Modelo
    {
        get { return modelo; }
    }
    
    public int VelocidadeAtual
    {
        get { return velocidadeAtual; }
        private set 
        { 
            if (value < 0)
            {
                velocidadeAtual = 0;
            }
            else
            {
                velocidadeAtual = value;
            }
        }
    }
    
    public Carro(string modelo)
    {
        this.modelo = modelo;
        this.velocidadeAtual = 0;
    }
    
    public void Acelerar(int valor)
    {
        VelocidadeAtual = velocidadeAtual + valor;
    }
    
    public void Frear(int valor)
    {
        VelocidadeAtual = velocidadeAtual - valor;
    }
}