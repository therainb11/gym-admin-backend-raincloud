namespace GymManagement.Domain.Accesos;

/// <summary>SucursalId nulo: el rol aplica a toda la organización.</summary>
public record UsuarioRol(Guid UsuarioId, Guid OrganizacionId, Guid? SucursalId, string Rol)
{
    public bool Cubre(Guid organizacionId, Guid sucursalId) =>
        OrganizacionId == organizacionId && (SucursalId is null || SucursalId == sucursalId);
}
