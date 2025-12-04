using System.Runtime.CompilerServices;

bool veriF = false;
bool veriG = false;
bool veriV = false;

bool verinom = true;
string nome1;
decimal salarioBase1;
do
{
    Console.Write("Digite seu nome: ");
    nome1 = Console.ReadLine();

    if (!string.IsNullOrWhiteSpace(nome1))
    {
        verinom = false;
    }
    else
    {
        Console.WriteLine("Nome inválido. Tente novamente.");
    }
}while(verinom);

bool veriSB = true;
do
{
    Console.Write("Digite seu salário: R$ ");
    string sb = Console.ReadLine();

    if (decimal.TryParse(sb, out salarioBase1))
    {
        veriSB = false;
    }
    else
    {
        Console.WriteLine("Salário inválido! Tente novamente.");
    }
} while (veriSB);

bool verifunc = true;
do
{
    Console.Write("Qual funcionario você é (Funcionário base = F || Gerente = G || Vendedor = V): ");
    string tipoFunc = Console.ReadLine().ToUpper();

    switch (tipoFunc)
    {
        case "F":
            veriF = true;
            verifunc = false;
            break;
        case "G":
            veriG = true;
            verifunc = false;
            break;
        case "V":
            veriV = true;
            verifunc = false;
            break;
        default:
            Console.WriteLine("Tipo de funcionário inválido. Tente novamente.");
            break;
    }
} while (verifunc);


Console.WriteLine($"Bem-vindo, {nome1}");
if (veriF)
{
    Funcionario f = new Funcionario(nome1, salarioBase1);
    Console.WriteLine($"Seu salário é: {f.CalcularSalario():C}");
}
else if (veriG)
{
    decimal bonus1;
    bool veribon = true;
    do
    {
        Console.Write("Qual seu bônus: R$ ");
        string bon = Console.ReadLine();

        if (decimal.TryParse(bon, out bonus1))
        {
            veribon = false;
        }
        else
        {
            Console.WriteLine("Digite um valor válido! Tente novamnete.");
        }
    } while (veribon);


    Funcionario g = new Gerente(nome1, salarioBase1, bonus1);
    Console.WriteLine($"Seu salário é: {g.CalcularSalario():C}");
}
else
{
    decimal comis = 0;
    bool vericomi = true;
    do
    {
        Console.Write("Qual sua comissão em %: ");
        string com = Console.ReadLine();

        if(decimal.TryParse(com, out comis))
        {
            vericomi = false;
        }
        else
        {
            Console.WriteLine("Valor inválido! Tente novamente.");
        }
    } while (vericomi);

    decimal vend = 0;
    bool verivend = true;
    do
    {
        Console.Write("Qual foi o valor de suas vendas: R$ ");
        string ven = Console.ReadLine();

        if(decimal.TryParse(ven, out vend))
        {
            verivend = false;
        }
        else
        {
            Console.WriteLine("Valor inválido! Tente novamente.");
        }
    } while (verivend);

    Funcionario v = new Vendedor(nome1, salarioBase1, comis, vend);
    Console.WriteLine($"Seu salário é: {v.CalcularSalario():C}");
}

public class Funcionario
{
    public string Nome { get; set; }
    public decimal SalarioBase { get; set; }
    public Funcionario(string nome, decimal salarioBase)
    {
        Nome = nome;
        SalarioBase = salarioBase;
    }
    public virtual decimal CalcularSalario()
    {
        return SalarioBase;
    }
}

public class Gerente : Funcionario
{
    public decimal Bonus { get; set; }

    public Gerente(string nome, decimal salarioBase, decimal bonus) : base(nome, salarioBase)
    {
        Bonus = bonus;
    }

    public override decimal CalcularSalario()
    {
        return SalarioBase + Bonus;
    }
}

public class Vendedor : Funcionario
{
    public decimal Comissao { get; set; }
    public decimal Vendido { get; set; }

    public Vendedor(string nome, decimal salarioBase, decimal comissao, decimal vendido) : base(nome, salarioBase)
    {
        Comissao = comissao;
        Vendido = vendido;
    }

    public override decimal CalcularSalario()
    {
        return SalarioBase + ((Comissao/100) * Vendido);
    }
}