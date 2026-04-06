class Trajeto
{
  public decimal kmInicial;
  public decimal kmFinal;

  public Trajeto(decimal kmInicial, decimal kmFinal)
  {
    this.kmInicial = kmInicial;
    this.kmFinal = kmFinal;
  }

  public decimal CalcularDistanciaPercorrida()
  {
    return kmFinal - kmInicial;
  }

  public decimal CalcularConsumoPorKm(decimal combustivelConsumido)
  {
    decimal distanciaPercorrida = CalcularDistanciaPercorrida();
    return distanciaPercorrida / combustivelConsumido;
  }

}