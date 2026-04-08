namespace Exercicio01;

class Program
{
  static void Main(string[] args)
  {
    Console.Write("> Digite o comprimento da caixa: ");
    decimal comprimento = Convert.ToDecimal(Console.ReadLine());

    Console.Write("> Digite a largura da caixa: ");
    decimal largura = Convert.ToDecimal(Console.ReadLine());

    Console.Write("> Digite a altura da caixa: ");
    decimal altura = Convert.ToDecimal(Console.ReadLine());

    CaixaRetangular caixaRetangular = new CaixaRetangular(comprimento, largura, altura);

    decimal volume = caixaRetangular.CalcularVolume();
    Console.WriteLine($"\nO volume da caixa retangular é: {volume} cm³");

    Console.ReadLine();
  }
}
