namespace Exercicio04;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("Digite a quilometragem inicial do veículo: ");
    decimal kmInicial = Convert.ToDecimal(Console.ReadLine());

    Console.Write("Digite a quilometragem final do veículo: ");
    decimal kmFinal = Convert.ToDecimal(Console.ReadLine());

    Console.Write("Digite a quantidade de combustível consumida (litros): ");
    decimal combustivelConsumido = Convert.ToDecimal(Console.ReadLine());

    Trajeto trajetoVeiculo = new Trajeto(kmInicial, kmFinal);
    decimal consumoPorKm = trajetoVeiculo.CalcularConsumoPorKm(combustivelConsumido);

    Console.WriteLine($"O consumo de combústivel durante o percurso foi de ~: {consumoPorKm} km/l");

    Console.ReadLine();
  }

}