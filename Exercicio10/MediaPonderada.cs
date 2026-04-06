class MediaPonderada
{

  public List<NotaProva> notasPesadas = new List<NotaProva>();

  public void IncluirNota(decimal nota, decimal peso)
  {
    NotaProva notaPesada = new NotaProva(nota, peso);
    notasPesadas.Add(notaPesada);
  }

  public decimal Calcular()
  {
    decimal somaNotaPesadas = notasPesadas.Sum(n => n.CalcularValorComPeso());
    decimal somaPesos = notasPesadas.Sum(n => n.peso);

    return somaNotaPesadas / somaPesos;
  }

}