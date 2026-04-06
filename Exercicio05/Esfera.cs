class Esfera
{
  public decimal raio;

  public Esfera(decimal raio)
  {
    this.raio = raio;
  }

  public decimal CalcularVolume()
  {
    return 4 / 3 * 3.14m * raio * raio * raio;
  }
}