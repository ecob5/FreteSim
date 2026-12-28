using FreteSim.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FreteSim.Api.Data;

public class FreteSimContext(DbContextOptions<FreteSimContext> opcoes) : DbContext(opcoes)
{
    public DbSet<Transportadora> Transportadoras => Set<Transportadora>();
    public DbSet<Cotacao> Cotacoes => Set<Cotacao>();
    public DbSet<ResultadoCotacao> ResultadosCotacoes => Set<ResultadoCotacao>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        var empresa = modelo.Entity<Transportadora>();
        empresa.Property(t => t.Nome).HasMaxLength(100);
        empresa.Property(t => t.TarifaBase).HasPrecision(10, 2);
        empresa.Property(t => t.ValorPorKg).HasPrecision(10, 2);
        empresa.HasIndex(t => t.Nome).IsUnique();

        var cotacao = modelo.Entity<Cotacao>();
        // datetime2 guarda o instante UTC sem registrar o fuso.
        cotacao.Property(c => c.CriadaEmUtc)
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()")
            .HasConversion(data => data, data => DateTime.SpecifyKind(data, DateTimeKind.Utc));
        cotacao.Property(c => c.CepOrigem).IsUnicode(false).HasMaxLength(8);
        cotacao.Property(c => c.CepDestino).IsUnicode(false).HasMaxLength(8);
        cotacao.Property(c => c.PesoKg).HasPrecision(9, 3);
        cotacao.Property(c => c.AlturaCm).HasPrecision(7, 2);
        cotacao.Property(c => c.LarguraCm).HasPrecision(7, 2);
        cotacao.Property(c => c.ComprimentoCm).HasPrecision(7, 2);

        var oferta = modelo.Entity<ResultadoCotacao>();
        oferta.Property(r => r.NomeTransportadora).HasMaxLength(100);
        oferta.Property(r => r.ValorFrete).HasPrecision(18, 2);
        oferta.HasIndex(r => new { r.CotacaoId, r.TransportadoraId }).IsUnique();
        oferta.HasOne<Cotacao>().WithMany(c => c.Resultados)
            .HasForeignKey(r => r.CotacaoId).OnDelete(DeleteBehavior.NoAction);
        oferta.HasOne<Transportadora>().WithMany()
            .HasForeignKey(r => r.TransportadoraId).OnDelete(DeleteBehavior.NoAction);
    }
}
