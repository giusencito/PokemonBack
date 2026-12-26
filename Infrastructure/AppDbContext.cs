using Common.Core.Application.Helper;
using Common.Core.Base;
using Domain.MoveAggregate;
using Domain.SpecieAggregate;
using Domain.TeamAggregate;
using Domain.TypeAggregate;
using Domain.UserAggregate;
using Infrastructure.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure
{
    internal class AppDbContext : IdentityDbContext<
        ApplicationUser,
        ApplicationRole,
        string,
        IdentityUserClaim<string>, 
        ApplicationUserRole, 
        IdentityUserLogin<string>, 
        IdentityRoleClaim<string>,
        IdentityUserToken<string>>
    {
        private readonly DateTimeHelper _helper = new DateTimeHelper();

        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }
        public DbSet<Move> Moves { get; set; }
        public DbSet<MoveTarget> MoveTargets { get; set; }
        public DbSet<PokemonMove> PokemonMoves { get; set; }
        public DbSet<StatChange> StatChanges { get; set; }
        public DbSet<PokemonGeneration> PokemonGenerations { get; set; }
        public DbSet<PokemonSpecie> PokemonSpecies { get; set; }
        public DbSet<Domain.TypeAggregate.Type> Types { get; set; }
        public DbSet<PokemonType> PokemonTypes { get; set; }
        public DbSet<TypeDamage> TypeDamages { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<TeamPokemon> TeamPokemons { get; set; }
        public DbSet<TeamPokemonMove> TeamPokemonMoves { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            ModelConfig(modelBuilder);
        }
        private void ModelConfig(ModelBuilder modelBuilder)
        {
            new MoveConfiguration(modelBuilder.Entity<Move>());
            new MoveTargetConfiguration(modelBuilder.Entity<MoveTarget>());
            new PokemonMoveConfiguration(modelBuilder.Entity<PokemonMove>());
            new StatChangeConfiguration(modelBuilder.Entity<StatChange>());
            new PokemonGenerationConfiguration(modelBuilder.Entity<PokemonGeneration>());
            new PokemonSpecieConfiguration(modelBuilder.Entity<PokemonSpecie>());
            new TypeConfiguration(modelBuilder.Entity<Domain.TypeAggregate.Type>());
            new PokemonTypeConfiguration(modelBuilder.Entity<PokemonType>());
            new TypeDamageConfiguration(modelBuilder.Entity<TypeDamage>());
            new TeamConfiguration(modelBuilder.Entity<Team>());
            new TeamPokemonConfiguration(modelBuilder.Entity<TeamPokemon>());
            new TeamPokemonMoveConfiguration(modelBuilder.Entity<TeamPokemonMove>());
            new RefreshTokenConfiguration(modelBuilder.Entity<RefreshToken>());

            modelBuilder.Entity<Move>().ToTable("Moves");
            modelBuilder.Entity<MoveTarget>().ToTable("MoveTargets");
            modelBuilder.Entity<PokemonMove>().ToTable("PokemonMoves");
            modelBuilder.Entity<StatChange>().ToTable("StatChanges");
            modelBuilder.Entity<PokemonGeneration>().ToTable("PokemonGenerations");
            modelBuilder.Entity<PokemonSpecie>().ToTable("PokemonSpecies");
            modelBuilder.Entity<Domain.TypeAggregate.Type>().ToTable("Types");
            modelBuilder.Entity<PokemonType>().ToTable("PokemonTypes");
            modelBuilder.Entity<TypeDamage>().ToTable("TypeDamages");
            modelBuilder.Entity<Team>().ToTable("Teams");
            modelBuilder.Entity<TeamPokemon>().ToTable("TeamPokemons");
            modelBuilder.Entity<TeamPokemonMove>().ToTable("TeamPokemonMoves");
            modelBuilder.Entity<RefreshToken>().ToTable("RefreshTokens");

        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (var entry in ChangeTracker.Entries<EntityBase>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.Created = _helper.DateTimePst();
                        break;
                    case EntityState.Modified:
                        entry.Entity.Modified = _helper.DateTimePst();
                        break;
                    case EntityState.Deleted:
                        entry.Entity.Deleted = _helper.DateTimePst();
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
