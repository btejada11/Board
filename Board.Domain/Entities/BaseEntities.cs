using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Board.Domain.Entities
{
    public abstract class BaseEntities
    {
        [Key]
        public int Id { get; set; }

    }
}
