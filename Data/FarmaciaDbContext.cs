using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class FarmaciaDbContext : DbContext
    {
        public FarmaciaDbContext(DbContextOptions<FarmaciaDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurações para Oracle
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.ToTable("CLIENTES");
                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Nome).HasColumnName("NOME");
                entity.Property(e => e.CPF).HasColumnName("CPF");
                entity.Property(e => e.Email).HasColumnName("EMAIL");
                entity.Property(e => e.Telefone).HasColumnName("TELEFONE");
                entity.Property(e => e.Endereco).HasColumnName("ENDERECO");
                entity.Property(e => e.DataCadastro).HasColumnName("DATA_CADASTRO");
            });

            modelBuilder.Entity<Produto>(entity =>
            {
                entity.ToTable("PRODUTOS");
                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Nome).HasColumnName("NOME");
                entity.Property(e => e.Descricao).HasColumnName("DESCRICAO");
                entity.Property(e => e.Preco).HasColumnName("PRECO").HasPrecision(10, 2);
                entity.Property(e => e.QuantidadeEstoque).HasColumnName("QUANTIDADE_ESTOQUE");
                entity.Property(e => e.Lote).HasColumnName("LOTE");
                entity.Property(e => e.DataValidade).HasColumnName("DATA_VALIDADE");
                entity.Property(e => e.ControladoReceita).HasColumnName("CONTROLADO_RECEITA");
                entity.Property(e => e.Ativo).HasColumnName("ATIVO");
                entity.Property(e => e.DataCadastro).HasColumnName("DATA_CADASTRO");
            });

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("USUARIOS");
                entity.Property(e => e.Id).HasColumnName("ID");
                entity.Property(e => e.Username).HasColumnName("USERNAME");
                entity.Property(e => e.Senha).HasColumnName("SENHA");
                entity.Property(e => e.NomeCompleto).HasColumnName("NOME_COMPLETO");
                entity.Property(e => e.Email).HasColumnName("EMAIL");
                entity.Property(e => e.Ativo).HasColumnName("ATIVO");
                entity.Property(e => e.DataCriacao).HasColumnName("DATA_CRIACAO");
            });
        }
    }
}
