using BlazorBiblioteca.Shared;
using Microsoft.EntityFrameworkCore;

namespace BlazorBiblioteca.Context
{
    public class BibliotecaDBContext : DbContext
    {
        //-------Inicializa la instancia de la clase DBContext-------//
        public BibliotecaDBContext(DbContextOptions<BibliotecaDBContext> options) : base(options)
        {
        }

        //-------------Model-------------//
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }

        //-------Referencia entre la clase Libro y la tabla Libros-------//
        public DbSet<Libro> Libros { get; set; }
    }
}