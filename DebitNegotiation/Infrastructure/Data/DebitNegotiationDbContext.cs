﻿using Microsoft.EntityFrameworkCore;
using DebitNegotiation.Domain.Entities;
using DebitNegotiation.Domain.Enums;

namespace DebitNegotiation.Infrastructure.Data;

/// <summary>
/// Contexto do banco de dados para a aplicação de negociação de débitos
/// </summary>
public class DebitNegotiationDbContext : DbContext
{
    public DebitNegotiationDbContext(DbContextOptions<DebitNegotiationDbContext> options)
        : base(options)
    {
    }

    /// <summary>DbSet de usuários</summary>
    public DbSet<User> Users { get; set; } = null!;

    /// <summary>DbSet de débitos</summary>
    public DbSet<Debit> Debits { get; set; } = null!;

    /// <summary>DbSet de sessões de negociação</summary>
    public DbSet<NegotiationSession> NegotiationSessions { get; set; } = null!;

    /// <summary>Configuração do modelo de dados</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuração da entidade User
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.TaxId).IsRequired().HasMaxLength(14);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            // Índices
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.TaxId).IsUnique();

            // Relacionamento com Debit
            entity.HasMany(e => e.Debits)
                .WithOne(d => d.User)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configuração da entidade Debit
        modelBuilder.Entity<Debit>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.UserId).IsRequired();
            entity.Property(e => e.Amount).IsRequired().HasPrecision(12, 2);
            entity.Property(e => e.DueDate).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            // Índices
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Status);

            // Relacionamento com NegotiationSession
            entity.HasMany(e => e.NegotiationSessions)
                .WithOne(ns => ns.Debit)
                .HasForeignKey(ns => ns.DebitId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configuração da entidade NegotiationSession
        modelBuilder.Entity<NegotiationSession>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DebitId).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.StartDate).IsRequired();
            entity.Property(e => e.EndDate);
            entity.Property(e => e.ProposedAmount).HasPrecision(12, 2);
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();

            // Índices
            entity.HasIndex(e => e.DebitId);
            entity.HasIndex(e => e.Status);
        });
    }
}

