namespace GymManagement.Domain.Accesos;

public static class Roles
{
    public const string AdminFranquicia = "admin_franquicia";
    public const string AdminSucursal = "admin_sucursal";
    public const string Recepcion = "recepcion";

    // Contemplado, sin prioridad: el gimnasio previsto no tiene entrenadores.
    public const string Entrenador = "entrenador";
}
