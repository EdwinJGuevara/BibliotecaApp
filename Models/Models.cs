using System;

namespace BibliotecaApp.Models
{
    public abstract class Entidad
    {
        public int Id { get; set; }
    }

    public class Book : Entidad
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public int CopiasTotales { get; set; }
        public int CopiasDisponibles { get; set; }
        public int VecesPrestado { get; set; } = 0;
    }

    public abstract class Usuario : Entidad
    {
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public abstract int ObtenerDiasMaxPrestamo();
    }

    public class UsuarioEstudiante : Usuario
    {
        public string Carrera { get; set; }
        public override int ObtenerDiasMaxPrestamo() => 14;
    }

    public class UsuarioProfesor : Usuario
    {
        public string Departamento { get; set; }
        public override int ObtenerDiasMaxPrestamo() => 30;
    }

    public class Prestamo : Entidad
    {
        public int BookId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucionEstimada { get; set; }
        public DateTime? FechaDevolucionReal { get; set; }
        public bool EstaDevuelto => FechaDevolucionReal.HasValue;
    }
}

