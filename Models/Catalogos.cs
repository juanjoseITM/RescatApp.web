namespace RescatApp.Web.Models
{
    // Valores de las tablas de catálogo de la BD; la API los recibe y devuelve por nombre.
    // shortcut: copiados a mano de la BD; si cambian los catálogos hay que actualizarlos aquí (o exponer un endpoint de catálogos)
    public static class Catalogos
    {
        public static readonly string[] Roles = { "Adoptante", "Refugio", "Administrador" };
        public static readonly string[] Tamanos = { "Pequeño", "Mediano", "Grande", "Muy Grande" };
        public static readonly string[] EstadosSalud = { "Excelente", "Bueno", "En Tratamiento", "Delicado", "Recuperación" };
        public static readonly string[] EstadosAdopcion = { "Disponible", "En Proceso", "Adoptado", "No Disponible" };
        public static readonly string[] EstadosSolicitud = { "Pendiente", "En Revisión", "Aprobada", "Rechazada", "Cancelada" };
        public static readonly string[] Sexos = { "Macho", "Hembra" };
    }
}
