using System.Text;


// ser vai definir o valor da regra
var chevrolet = new Carro("Sedan", "Chevrolet", "Onix", 2024, 110, Cores.Preto);
var ford = new Carro("SUV", "Ford", "EcoSport", 2018, 120, Cores.Cinza);
var fiat = new Carro("Toro", Cores.Vermelho);

Console.WriteLine($"Modelo 1: {chevrolet.Modelo}\n");
Console.WriteLine($"Modelo 2: {ford.Modelo}\n");
Console.WriteLine($"Modelo 3: {fiat.Modelo}\n");

chevrolet.Acelerar(chevrolet.Marca);
chevrolet.Frear();
Console.WriteLine($"Potencia 3: {chevrolet.VelecidadeMaxima(chevrolet.Potencia)}\n");
Console.WriteLine($"Potencia Aumentada: {chevrolet.AumentarPotencia(5)}\n");

var novaPotencia = chevrolet.AumentarPotenciaVelocidade(10, out double velocidade);
Console.WriteLine($"Nova potencia + 7 = {novaPotencia} e velocidade {velocidade}\n");

chevrolet.ExibirInfo();
//chevrolet.ExibirInfo(potencia: ford.Potencia, modelo: ford.Modelo, montadora: ford.Montadora, marca: ford.Marca);
ford.ExibirInfo();

//Carro.ObterValorIpva();
var valorIvpa = Carro.ValorIpva;
Console.WriteLine($"Valor do ipva statico para todos: {valorIvpa}\n");

Cliente c1 = new("Jose", 17, "Josesilva@gmail.com");
c1.ExibirInfo();
public class Carro
{
    public string Modelo;
    public string Montadora;
    public string Marca;
    private int ano;
    public int Ano
    {
        get
        {
            return ano;
        }
        set
        {
            if (value < 2000)
            {
                ano = 2000;
            }
            else if (value > 2022)
            {
                ano = 2022;
            }
            else
            {
                ano = value;
            }

        }
    }

    public int Potencia;

    public Cores Cores { get; set; }

    public static double ValorIpva;

    //construtor static
    static Carro()
    {
        ValorIpva = 9;
    }

    // expressions body
    public Carro(string modelo, Cores cor)
    {
        this.Modelo = modelo;
        this.Cores = cor;
    }

    public Carro(string modelo, string montadora, string marca, int ano, int potencia, Cores cor) : this(modelo, cor)
    {
        this.Montadora = montadora;
        this.Marca = marca;
        this.Ano = ano;
        this.Potencia = potencia;
    }

    //public static void ObterValorIpva() => ValorIpva = 8;

    // esse metodo possuia parametros
    public void ExibirInfo()
    {
        //ObterValorIpva();
        /*        var anoVeiculo = "Sem ano";
                if (ano.HasValue)
                {
                    anoVeiculo = Convert.ToString(ano.Value);
                }*/
        StringBuilder sb = new StringBuilder();
        sb.Append($"Modelo: {Modelo}\n")
            .Append($"Montadora: {Montadora}\n")
            .Append($"Marca: {Marca}\n")
            .Append($"Ano: {Ano}\n")
            /*            .Append($"Ano: {anoVeiculo} \n")*/
            .Append($"Potencia: {Potencia} \n")
        .Append($"Valor do IPVA: {ValorIpva}\n")
        .Append($"Cor: {Cores}");
        Console.WriteLine(sb.ToString());
    }

    public int AumentarPotenciaVelocidade(int potencia, out double velocidade)
    {
        velocidade = potencia * 1.75;
        potencia += 7;
        return potencia;
    }

    public int AumentarPotencia(int potencia)
    {
        return potencia + 3;
    }

    public void AumentarPotencia(ref int potencia)
    {
        potencia += 5;
    }

    public double VelecidadeMaxima(int potencia)
    {
        if (potencia < 0)
        {
            return 0;
        }
        return potencia * 1.75;
    }
    public void Acelerar(string marca)
    {
        Console.WriteLine($"Acelerando o {marca}");
    }

    public void Frear()
    {
        Console.WriteLine($"Freando o {this.Marca}");
    }
}

struct Cliente
{

    public string Nome { get; set; }
    private int idade;
    public int Idade
    {
        get { return idade; }
        set
        {
            if (value < 18)
            {
                idade = 18;
            }
            else
            {
                Idade = value;
            }
        }
    }
    public string Email { get; set; }

    public Cliente(string nome, int idade, string email)
    {
        this.Nome = nome;
        this.Idade = idade;
        this.Email = email;
    }

    public void ExibirInfo()
    {
        StringBuilder infos = new();
        infos.Append(this.Nome).Append(this.Idade)
            .Append(this.Email);
        Console.WriteLine($"Infos: {infos}");
    }
}

public enum Cores
{
    Branco,
    Vermelho,
    Preto,
    Cinza,
    Prata,
    Azul
}

