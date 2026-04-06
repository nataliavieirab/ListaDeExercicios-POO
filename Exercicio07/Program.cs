namespace Exercicio07;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("Digite o salário base do vendedor: ");
    decimal salarioBase = Convert.ToDecimal(Console.ReadLine());

    Salario salario = new Salario(salarioBase);

    Console.Write("Digite o total de vendas: ");
    salario.AtualizarTotalVendas(Convert.ToDecimal(Console.ReadLine()));

    Console.Write("Digite o percentual: ");
    decimal percentual = Convert.ToDecimal(Console.ReadLine()) / 100;

    decimal salarioFinal = salario.CalcularSalarioFinal(percentual);

    Console.WriteLine("-----------------------------------------------------");
    Console.WriteLine($"Salário total do vendedor: {salarioFinal}");

    Console.ReadLine();
  }
}
