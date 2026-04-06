namespace Exercicio05;
// Crie um programa para calcular o volume de uma esfera
class Program
{
  static void Main(string[] args)
  {
    Console.Write("Digite o raio da esfera em centímetros: ");
    decimal raio = Convert.ToDecimal(Console.ReadLine());

    Esfera esfera = new Esfera(raio);
    decimal volume = esfera.CalcularVolume();

    Console.WriteLine($"\nO volume da esfera é: {volume} cm³");
  }
}
