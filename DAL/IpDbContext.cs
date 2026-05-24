using System.Diagnostics;
using System.Linq.Expressions;
using IP.BL.Domain.Projects;
using IP.BL.Domain.Projects.Ideas;
using IP.BL.Domain.Projects.Surveys;
using IP.BL.Domain.Tenant;
using IP.BL.Domain.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;

namespace IP.DAL;

public class IpDbContext(
    DbContextOptions<IpDbContext> options,
    TenantContext tenantContext
): IdentityDbContext<ApplicationUser>(options), IDataProtectionKeyContext
{
    #region Properties
    public DbSet<ContactDetail> ContactDetail { get; set; }
    public DbSet<Idea> Idea { get; set; }
    public DbSet<Reaction> Reaction { get; set; }
    public DbSet<Session> Session { get; set; }
    public DbSet<Survey> Survey { get; set; }
    public DbSet<Project> Project { get; set; }
    public DbSet<Image>  Image { get; set; }
    public DbSet<SocialMediaPost> SocialMediaPost { get; set; }
    public DbSet<CompanyUser> CompanyUser { get; set; }
    public DbSet<SharedPlatform> SharedPlatform { get; set; }
    public DbSet<Question> Question { get; set; }
    public DbSet<Answer> Answer { get; set; }
    public DbSet<Option> Option { get; set; }
    public DbSet<Owner> Owner { get; set; }
    public DbSet<Emoji> Emoji { get; set; }
    public DbSet<SessionEmoji> SessionEmoji { get; set; }
    public DbSet<Topic> Topic { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<ProjectPrompt> ProjectPrompt { get; set; }
    
    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }
    #endregion
    
    #region Tenant Context
    public Guid TenantId =>
        tenantContext?.Tenant?.Id
        ?? throw new InvalidOperationException("Tenant is not set");
    #endregion

    #region Config
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.LogTo(message => Debug.WriteLine(message), LogLevel.Information);
    }

    public bool CreateDatabase(bool dropDatabase)
    {
        if (dropDatabase)
        {
            Database.EnsureDeleted();
        }

        return Database.EnsureCreated();
    }
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var tenantedModels = modelBuilder.Model.GetEntityTypes()
            .Where(entity =>
                typeof(ITenanted).IsAssignableFrom(entity.ClrType)
                && entity.ClrType != typeof(ApplicationUser));

        foreach (var tenantedModel in tenantedModels)
        {
            modelBuilder.Entity(tenantedModel.ClrType)
                .HasQueryFilterForInterface((ITenanted e) =>
                    tenantContext.Tenant != null &&
                    (tenantContext.IsAdminTenant || e.TenantId == tenantContext.Tenant.Id)
                )
                .HasIndex(nameof(ITenanted.TenantId));

            modelBuilder.Entity(tenantedModel.ClrType)
                .Property(nameof(ITenanted.TenantId))
                .IsRequired()
                .HasValueGenerator<TenantIdValueGenerator>();
        }
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(IpDbContext).Assembly);
        
        base.OnModelCreating(modelBuilder);

        #region ContactDetail
        modelBuilder.Entity<ContactDetail>()
            .HasMany(c => c.Ideas)
            .WithOne(i => i.ContactDetail);

        modelBuilder.Entity<ContactDetail>()
            .HasMany(c => c.Reactions)
            .WithOne(r => r.ContactDetail);

        modelBuilder.Entity<ContactDetail>()
            .HasOne(c => c.Answer)
            .WithOne(a => a.Contact)
            .HasForeignKey<Answer>(a => a.ContactInfoId);
        #endregion

        #region Idea
        modelBuilder.Entity<Idea>()
            .HasMany(i => i.Reactions)
            .WithOne(r => r.Idea);

        modelBuilder.Entity<Idea>()
            .HasOne(i => i.Session)
            .WithMany(s => s.Ideas);

        modelBuilder.Entity<Idea>()
            .HasOne(i => i.Project)
            .WithMany(p => p.Ideas);
        #endregion
        
        #region Topic

        modelBuilder.Entity<Topic>()
            .HasMany(t => t.Ideas)
            .WithOne(i => i.Topic);
        
        #endregion

        #region Reaction
        modelBuilder.Entity<Reaction>()
            .HasOne(r => r.Session)
            .WithMany(s => s.Reactions);
        #endregion

        #region Survey
        modelBuilder.Entity<Survey>()
            .HasOne(s => s.Project)
            .WithMany(p => p.Surveys);

        modelBuilder.Entity<Survey>()
            .HasMany(s => s.Questions)
            .WithOne(q => q.Survey);
        
        modelBuilder.Entity<Survey>()
            .HasMany(s => s.Sessions)
            .WithOne(s =>  s.Survey);
        #endregion

        #region Question
        modelBuilder.Entity<Question>()
            .HasMany(q => q.Options)
            .WithOne(o => o.Question);

        modelBuilder.Entity<Question>()
            .HasMany(q => q.Answers)
            .WithOne(a => a.Question);
        #endregion
        
        #region Project
        modelBuilder.Entity<Project>()
            .Property(p => p.Theme);
        
        modelBuilder.Entity<Project>()
            .HasMany(p => p.SocialMediaPosts)
            .WithOne(p => p.Project);

        modelBuilder.Entity<Project>()
            .HasMany(p => p.ProjectPrompts)
            .WithOne(pp => pp.Project);

        modelBuilder.Entity<Project>()
            .HasMany(p => p.Images)
            .WithOne(i => i.Project);
        
        modelBuilder.Entity<Project>()
            .HasMany(p => p.Topics)
            .WithOne(t => t.Project);
        
        modelBuilder.Entity<ProjectPrompt>()
            .HasIndex(pp => new { pp.ProjectId, pp.Service, pp.PromptName })
            .IsUnique();
        #endregion

        #region SharedPlatform
        modelBuilder.Entity<SharedPlatform>()
            .HasMany(d => d.CompanyUsers)
            .WithOne(c => c.SharedPlatform);

        modelBuilder.Entity<SharedPlatform>()
            .HasMany(d => d.SharedPlatformOwners)
            .WithOne(c => c.SharedPlatform);
        #endregion

        #region Emoji
        modelBuilder.Entity<Emoji>()
            .HasOne(e => e.Idea)
            .WithMany(i => i.Emojis);

        modelBuilder.Entity<Emoji>()
            .HasOne(e => e.Reaction)
            .WithMany(r => r.Emojis);
        #endregion

        #region SessionEmoji

        modelBuilder.Entity<SessionEmoji>()
            .HasOne(s => s.Idea)
            .WithMany(i => i.EmojiSession)
            .HasForeignKey(s => s.IdeaId);
        
        modelBuilder.Entity<SessionEmoji>()
            .HasOne(s => s.Reaction)
            .WithMany(r => r.EmojiSession)
            .HasForeignKey(s => s.ReactionId);
        
        modelBuilder.Entity<SessionEmoji>()
            .HasIndex(s => new { s.SessionValue, s.EmojiName , s.IdeaId })
            .IsUnique();
        
        modelBuilder.Entity<SessionEmoji>()
            .HasIndex(s => new { s.SessionValue, s.EmojiName , s.ReactionId })
            .IsUnique();

        #endregion
    }
}

public class TenantIdValueGenerator : ValueGenerator<Guid>
{
    public override Guid Next(EntityEntry entry)
    {
        if (entry.Context is IpDbContext ipDbContext)
        {
            return ipDbContext.TenantId;
        }
        throw new InvalidOperationException("Could not generate new TenantID");
    }
    
    public override bool GeneratesTemporaryValues => false;
}

public static class QueryFilterExtentions
{
    public static EntityTypeBuilder HasQueryFilterForInterface<TInterface>(this EntityTypeBuilder entityTypeBuilder,
        Expression<Func<TInterface, bool>> filterExpression)
    {
        var param = Expression.Parameter(entityTypeBuilder.Metadata.ClrType);
        var body = ReplacingExpressionVisitor.Replace(filterExpression.Parameters.Single(), param,
            filterExpression.Body);

        var lambdaExpression = Expression.Lambda(body, param);

        return entityTypeBuilder.HasQueryFilter(lambdaExpression);
    }
}