namespace Exercicio09;

class Program
{
  static void Main(string[] args)
  {
    Console.WriteLine("=====================================================");
    Console.WriteLine("Calculo Média Harmônica!");
    Console.WriteLine("=====================================================");
    Console.WriteLine();

    Console.Write("Digite a quantidade de notas a serem calculadas: ");
    int quantidadeNotas = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine();

    MediaHarmonica media = new MediaHarmonica(quantidadeNotas);

    for (int i = 1; i <= quantidadeNotas; i++)
    {
      decimal nota;

      while (true)
      {
        Console.Write($"{i}- Digite a nota: ");
        nota = Convert.ToDecimal(Console.ReadLine());

        if (nota != 0)
          break;

        Console.WriteLine("Nota não pode ser zero.");
      }

      media.IncluirNota(nota);
    }

    decimal mediaHarmonica = media.Calcular();

    Console.WriteLine();
    Console.WriteLine($">> Média Harmônica: {mediaHarmonica:F2}");

    Console.ReadLine();
  }
}
