namespace SistemaEmisionSegurosLafise.Domain.Entities;

public class Cobertura
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal MontoCobertura { get; set; }

    public ICollection<PolizaCobertura> PolizaCoberturas { get; set; } = new List<PolizaCobertura>();
}
