namespace Exercicio08;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("Digite o raio da lata: ");
    decimal raio = Convert.ToDecimal(Console.ReadLine());

    Console.Write("Digite a altura da lata: ");
    decimal altura = Convert.ToDecimal(Console.ReadLine());

    Lata lata = new Lata(raio, altura);
    decimal volume = lata.CalcularVolume();

    Console.WriteLine($"O volume da lata é: {volume.ToString("F2")} cm³");

    Console.ReadLine();
  }
}
