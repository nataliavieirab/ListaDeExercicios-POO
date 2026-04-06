namespace Exercicio06;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("Digite a temperatura em Celsius: ");
    decimal valorCelsius = Convert.ToDecimal(Console.ReadLine());

    Temperatura temperatura = new Temperatura(valorCelsius);
    decimal valorFahrenheit = temperatura.ParaFahrenheit();

    Console.WriteLine($"{valorCelsius}°C = {valorFahrenheit}°F");

    Console.ReadLine();
  }
}
