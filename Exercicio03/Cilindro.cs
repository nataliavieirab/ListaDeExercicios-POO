class Cilindro
{
  public decimal raio;
  public decimal altura;

  public Cilindro(decimal r, decimal alt)
  {
    this.raio = r;
    this.altura = alt;
  }
  public decimal CalcularAreaBase()
  {
    return 3.14m * raio * raio;
  }

  public decimal CalcularVolume()
  {
    decimal areaBase = CalcularAreaBase();
    return areaBase * altura;
  }

}