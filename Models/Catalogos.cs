namespace RescatApp.Web.Models
{
    public static class Catalogos
    {
        public static readonly string[] Roles = { "Adoptante", "Rescatista", "Administrador" };
        public static readonly string[] Tamanos = { "Pequeño", "Mediano", "Grande", "Muy Grande" };
        public static readonly string[] EstadosSalud = { "Excelente", "Bueno", "En Tratamiento", "Delicado", "Recuperación" };
        public static readonly string[] EstadosAdopcion = { "Disponible", "En Proceso", "Adoptado", "No Disponible" };
        public static readonly string[] EstadosSolicitud = { "Pendiente", "En Revisión", "Aprobada", "Rechazada", "Cancelada" };
        public static readonly string[] Sexos = { "Macho", "Hembra" };
    }
}