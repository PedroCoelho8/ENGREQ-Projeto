using BackendApi.Persistence.Configurations;
using Domain.Amaps;
using Domain.Catalogos;
using Domain.Co_produtores;
using Domain.Entregas;
using Domain.Gestores;
using Domain.Notificacoes;
using Domain.Ofertas;
using Domain.Pagamentos;
using Domain.Produtores;
using Domain.Produtos;
using Domain.Subscricoes;
using Domain.Users; // Ajuste no namespace para a classe User
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence;

public class BackendContext(DbContextOptions<BackendContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new SubscriptionPeriodConfig());
        modelBuilder.ApplyConfiguration(new SubscricaoConfig());
        modelBuilder.ApplyConfiguration(new PagamentoConfig());
        modelBuilder.ApplyConfiguration(new ProdutoQuantidadeConfig());
        modelBuilder.ApplyConfiguration(new CoProdutorConfig());
        modelBuilder.ApplyConfiguration(new EntregaConfig());
        
        modelBuilder.ApplyConfiguration(new OfertaConfig());
        modelBuilder.ApplyConfiguration(new CabazOfertaConfig());
        modelBuilder.ApplyConfiguration(new ProdutoOfertaConfig());

        modelBuilder.ApplyConfiguration(new NotificacaoConfig());
        
        modelBuilder.ApplyConfiguration(new CabazConfiguration());
        modelBuilder.ApplyConfiguration(new CatalogoConfiguration());
        modelBuilder.ApplyConfiguration(new ProdutoConfiguration());
        modelBuilder.ApplyConfiguration(new ProdutorConfiguration());
        
        modelBuilder.ApplyConfiguration(new GestorConfig());

        modelBuilder.ApplyConfiguration(new UserConfig()); // Adiciona configuração para User

        base.OnModelCreating(modelBuilder);
    }

    public DbSet<SubscriptionPeriod> SubscriptionPeriods { get; init; } = null!;
    public DbSet<Subscricao> Subscricoes { get; init; } = null!;
    public DbSet<Pagamento> Pagamentos { get; init; } = null!;
    public DbSet<Coprodutor> Coprodutores { get; set; } = null!;
    public DbSet<Entrega> Entregas { get; set; } = null!;

    public DbSet<Oferta> Ofertas { get; set; } = null!;
    public DbSet<CabazOferta> Cabazesoferta { get; set; } = null!;
    public DbSet<ProdutoOferta> ProdutosOferta { get; set; } = null!;
    
    public DbSet<Notificacao> Notificacoes { get; set; } = null!;

    public DbSet<Produtor> Produtores { get; set; } = null!;
	public DbSet<Catalogo> Catalogos { get; set; } = null!;
	public DbSet<Produto> Produtos { get; set; } = null!;
	public DbSet<Cabaz> Cabazes { get; set; } = null!;
	
	public DbSet<User> Users { get; set; } = null!; // DbSet para User
	
	public DbSet<Gestor> Gestores { get; set; } = null!;
	
	public DbSet<Amap> Amaps { get; set; } = null!;
}