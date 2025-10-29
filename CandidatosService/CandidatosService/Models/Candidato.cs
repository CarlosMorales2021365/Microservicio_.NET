using System.ComponentModel.DataAnnotations;

namespace CandidatosService.Models
{
    public class Candidato
    {
        [Key]
        public string Codigo { get; set; } = null!;

        public string Nombre { get; set; } = null!;

        public string Direccion { get; set; } = null!;

        public string FechaNacimiento { get; set; } = null!;
    }
}