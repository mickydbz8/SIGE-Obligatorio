namespace SIGE.Models;

public class UnidadeResponse
{
    public int Id { get; set; }

    public string Numero { get; set; } = "";

    public int Piso { get; set; }

    public string Tipo { get; set; } = "";

    public string? Descripcion { get; set; }

    public bool? Activa { get; set; }
}
