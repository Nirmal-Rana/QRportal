using Microsoft.EntityFrameworkCore;
using QRportal.Models;
public class QRportalDbContext : DbContext
{
    public QRportalDbContext(DbContextOptions<QRportalDbContext> options)
    : base(options) { }
    public DbSet<Note> Notes { get; set; }
    public DbSet<CProgram> Programs { get; set; }
    public DbSet<Staff> Details { get; set; }
    public DbSet<Exam_Schedule> Detail { get; set; }
    public DbSet<Library> Books { get; set; }
    public DbSet<Formats> Formats { get; set; }


}