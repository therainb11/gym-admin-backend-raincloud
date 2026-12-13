namespace GymManagement.Domain.Organizaciones;

public class Organizacion
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required string Nombre { get; set; }
    public bool Activa { get; set; } = true;
}
