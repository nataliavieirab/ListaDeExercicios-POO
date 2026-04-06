namespace Exercicio10;

class Program
{
  static void Main(string[] args)
  {
    Console.WriteLine("=====================================================");
    Console.WriteLine("Calculo Média Ponderada!");
    Console.WriteLine("=====================================================");
    Console.WriteLine();

    MediaPonderada media = new MediaPonderada();

    Console.WriteLine(">> Primeira Nota");

    Console.Write("Digite a nota: ");
    decimal nota1 = Convert.ToDecimal(Console.ReadLine());

    Console.Write("Digite o peso: ");
    decimal peso1 = Convert.ToDecimal(Console.ReadLine());

    media.IncluirNota(nota1, peso1);

    Console.WriteLine();
    Console.WriteLine(">> Segunda Nota ");

    Console.Write("Digite a nota da segunda prova: ");
    decimal nota2 = Convert.ToDecimal(Console.ReadLine());

    Console.Write("Digite o peso: ");
    decimal peso2 = Convert.ToDecimal(Console.ReadLine());

    media.IncluirNota(nota2, peso2);

    decimal mediaPonderada = media.Calcular();

    Console.WriteLine();
    Console.Write($">> Média Ponderada:{mediaPonderada:F2}");

    Console.ReadLine();
  }
}
