namespace Exercicio02;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("Digite a temperatura em Fahrenheint: ");
    decimal valorFahrenheit = Convert.ToDecimal(Console.ReadLine());

    Temperatura temperatura = new Temperatura(valorFahrenheit);
    decimal valorCelcius = temperatura.ParaCelcius();

    Console.WriteLine($"{valorFahrenheit}°C = {valorCelcius}°F");

    Console.ReadLine();
  }
}
