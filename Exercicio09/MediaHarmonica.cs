class MediaHarmonica
{

  public int quantidadeNotas;
  public decimal soma = 0;

  public MediaHarmonica(int quantidadeNotas)
  {
    this.quantidadeNotas = quantidadeNotas;
  }

  public void IncluirNota(decimal nota)
  {
    decimal inversoNota = 1 / nota;
    soma += inversoNota;
  }

  public decimal Calcular()
  {
    return quantidadeNotas / soma;
  }
}