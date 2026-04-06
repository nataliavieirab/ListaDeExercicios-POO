class Temperatura
{
  public decimal valorEmCelsius;

  public Temperatura(decimal valorCelcius)
  {
    this.valorEmCelsius = valorCelcius;
  }

  public decimal ParaFahrenheit()
  {
    return (9m / 5m * valorEmCelsius) + 32;
  }
}