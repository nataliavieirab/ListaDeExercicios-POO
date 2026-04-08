class CaixaRetangular
{
  public decimal comprimento;
  public decimal largura;
  public decimal altura;
  public decimal volume;

  public CaixaRetangular(decimal cm, decimal lg, decimal alt)
  {
    this.comprimento = cm;
    this.largura = lg;
    this.altura = alt;
  }
  public decimal CalcularVolume()
  {
    return comprimento * largura * altura;
  }

}