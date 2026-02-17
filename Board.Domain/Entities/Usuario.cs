using System;
using System.Collections.Generic;
using System.Text;

namespace Board.Domain.Entities
{
    public class Usuario : BaseEntities
    {
        public Usuario() {
        
            Tareas = new HashSet<Tarea>();
        
        }
       public string PrimerNombre { get; set; }
        public string SegundoNombre { get; set; }

        public string PrimerApellido { get; set; }

        public string SegundoApellido { get; set; }

        //ya se cumplio el 1 a muchos
        public ICollection<Tarea> Tareas { get; set; }

    }
}
