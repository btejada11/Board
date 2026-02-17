using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Board.Domain.Entities
{
    public class Tarea : BaseEntities
    {
        public string Titulo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public decimal Durancion { get; set; }

        [ForeignKey("Usuario")]
        public int UsuarioId { get; set; }
        //Propiedad de navegación, me va a servir para relación foranea
        public Usuario Usuario { get; set; }
       
    }
}
