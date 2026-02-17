using Board.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Board.Data
{
    public class BoardContext : DbContext
    {
        public BoardContext(DbContextOptions<BoardContext> options) : base(options) { 
        

        
        }
        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

    }
}
