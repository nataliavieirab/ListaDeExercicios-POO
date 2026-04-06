namespace Exercicio03;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("Digite o raio do cilindro: ");
    decimal raio = Convert.ToDecimal(Console.ReadLine());

    Console.Write("Digite a altura do cilindro: ");
    decimal altura = Convert.ToDecimal(Console.ReadLine());

    Cilindro cilindro = new Cilindro(raio, altura);
    decimal volume = cilindro.CalcularVolume();

    Console.WriteLine($"O volume do cilindro é: {volume.ToString("F2")} cm³");

    Console.ReadLine();
  }
}
