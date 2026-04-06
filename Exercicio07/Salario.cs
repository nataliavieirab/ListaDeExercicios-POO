class Salario
{
  public decimal salarioBase;
  public decimal totalVendas;


  public Salario(decimal salarioBase)
  {
    this.salarioBase = salarioBase;
  }

  public void AtualizarTotalVendas(decimal totalVendas)
  {
    this.totalVendas = totalVendas;
  }

  public decimal CalcularSalarioFinal(decimal percentual)
  {
    return salarioBase + (percentual * totalVendas);
  }
}