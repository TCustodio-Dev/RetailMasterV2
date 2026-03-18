using System;
using System.Collections.Generic;
using RetailMasterV2.Models;
using Microsoft.EntityFrameworkCore;

namespace RetailMasterV2.Contex
{
    public partial class Projetinho_docriaContext : DbContext
    {
        public Projetinho_docriaContext()
        {
        }

        public Projetinho_docriaContext(DbContextOptions<Projetinho_docriaContext> options)
            : base(options)
        {
        }

        public virtual DbSet<tb_clientes> tb_clientes { get; set; }

        public virtual DbSet<tb_fornecedores> tb_fornecedores { get; set; }

        public virtual DbSet<tb_funcionarios> tb_funcionarios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

           => optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;" +"Initial Catalog=Projetinho_docria;" + "Persist Security Info=True;" +"User ID=sa;" +"Password=93Thiago2610;" +"TrustServerCertificate=True;" + "Encrypt=False;"
);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

