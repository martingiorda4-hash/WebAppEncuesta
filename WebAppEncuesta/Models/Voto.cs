using System.ComponentModel.DataAnnotations;

namespace WebAppEncuesta.Models
{
    public class Voto
    {
        public int Id { get; set; }
        public int Legajo { get; set; }
        [Display(Name = "Nombre Alumno")]
        public string NombreAlumno { get; set; }
        public int OpcionId { get; set; }

        public Opcion Opcion { get; set; }
    }
}
