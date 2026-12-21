namespace agpsi_backend.Models;

public class Avaliacao
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Nota { get; set; }
    public string Review { get; set; } = string.Empty;
}