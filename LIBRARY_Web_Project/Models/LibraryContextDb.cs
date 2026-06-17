using Microsoft.EntityFrameworkCore;

namespace LIBRARY_Web_Project.Models
{
    public class LibraryContextDb : DbContext
    {
        public LibraryContextDb(DbContextOptions<LibraryContextDb> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Book> Books { get; set; }

        public DbSet<Borrow> Borrows { get; set; }
    }
}