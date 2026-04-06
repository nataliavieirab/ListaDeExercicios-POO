class NotaProva
{
  public decimal valor;
  public decimal peso;

  public NotaProva(decimal valor, decimal peso)
  {
    this.valor = valor;
    this.peso = peso;
  }

  public decimal CalcularValorComPeso()
  {
    return valor * peso;
  }
}