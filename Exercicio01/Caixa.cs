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
  public void CalcularVolume()
  {
    volume = comprimento * largura * altura;
    Console.WriteLine($"\nO volume da caixa retangular é: {volume} cm³");
  }

}