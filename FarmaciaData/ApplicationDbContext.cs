using PrescricaoModel;
using PrescricaoRemedioModel;
using RemediosModel;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;


public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Prescricao> Prescricoes { get; set; }
    public DbSet<PrescricaoItem> PrescricaoItens { get; set; }
    public DbSet<Remedio> Remedios { get; set; }
}
