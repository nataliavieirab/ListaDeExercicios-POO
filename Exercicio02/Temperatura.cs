class Temperatura
{
  public decimal valorEmFahrenheit;

  public Temperatura(decimal valorFahrenheit)
  {
    this.valorEmFahrenheit = valorFahrenheit;
  }

  public decimal ParaCelcius()
  {
    return 5m / 9m * (valorEmFahrenheit - 32);
  }
}