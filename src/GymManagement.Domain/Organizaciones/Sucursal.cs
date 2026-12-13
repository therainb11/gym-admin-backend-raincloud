namespace GymManagement.Domain.Organizaciones;

public class Sucursal
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public required Guid OrganizacionId { get; init; }
    public required string Nombre { get; set; }
    public bool Activa { get; set; } = true;
}
