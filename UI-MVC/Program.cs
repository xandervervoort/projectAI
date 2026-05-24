using AspNetCoreLiveMonitoring.Extensions;
using Community.Microsoft.Extensions.Caching.PostgreSql;
using Google.Cloud.AIPlatform.V1;
using Google.Cloud.TextToSpeech.V1;
using Google.Cloud.SecretManager.V1;
using IP.BL;
using IP.BL.AI;
using IP.BL.AI.Clients;
using IP.BL.AI.Providers;
using IP.BL.AI.Services;
using IP.BL.ContactManager;
using IP.BL.Domain.Tenant;
using IP.BL.IdeaManager;
using IP.BL.OptionManager;
using IP.BL.ProjectManager;
using IP.BL.QuestionManager;
using IP.BL.SessionManager;
using IP.BL.TenantManager;
using IP.BL.Storage;
using IP.DAL;
using IP.DAL.ContactRepo;
using IP.DAL.IIdeaRepo;
using IP.DAL.OptionRepo;
using IP.DAL.ProjectRepo;
using IP.DAL.QuestionRepo;
using IP.DAL.SessionRepo;
using IP.DAL.SurveyRepo;
using IP.DAL.TenantRepo;
using IP.UI.MVC.AI;
using IP.UI.MVC.AI.Services;
using IP.UI.MVC.Controllers.Api;
using IP.UI.MVC.Identities;
using IP.UI.MVC.Middleware;
using IP.UI.MVC.Seeders;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Vite.AspNetCore;
using Endpoint = Google.Cloud.AIPlatform.V1.Endpoint;

#region Builder

var builder = WebApplication.CreateBuilder(args);

// Secrets ophalen uit Secret Manager (alleen op GCP VM)
var useSecretManager = Environment.GetEnvironmentVariable("USE_SECRET_MANAGER") == "true";

if (useSecretManager)
{
    var secretClient = SecretManagerServiceClient.Create();
    
    // Connection string ophalen
    var dbSecret = secretClient.AccessSecretVersion(
        "projects/our-truth-489011-h1/secrets/db-connection-string/versions/latest"
    );
    builder.Configuration["ConnectionStrings:DefaultConnection"] = 
        dbSecret.Payload.Data.ToStringUtf8();
    
    // Google Project ID ophalen
    var projectIdSecret = secretClient.AccessSecretVersion(
        "projects/our-truth-489011-h1/secrets/google-project-id/versions/latest"
    );
    builder.Configuration["Google:ProjectId"] = 
        projectIdSecret.Payload.Data.ToStringUtf8();
}

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'ApplicationDbContextConnection' not found.");

// Vite
builder.Services.AddViteServices(options =>
{
    options.Server.AutoRun = true;
});

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<IpDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IRepository, RepositoryEf>();
builder.Services.AddScoped<ISurveyRepo, SurveyRepo>();
builder.Services.AddScoped<IQuestionRepo, QuestionRepo>();
builder.Services.AddScoped<IOptionRepository, OptionRepository>();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<IContactRepo, ContactRepo>();
builder.Services.AddScoped<IProjectRepo, ProjectRepo>();
builder.Services.AddScoped<ISessionRepo, SessionRepo>();
builder.Services.AddScoped<IIdeaRepo, IdeaRepo>();
var env = builder.Environment;

if (env.IsDevelopment())
{
    builder.Services.AddScoped<IStorageService, LocalStorageService>();
}
else
{
    builder.Services.AddScoped<IStorageService, GcsStorageService>();
}

builder.Services.AddScoped<IManager, Manager>();
builder.Services.AddScoped<ISurveyManager, SurveyManager>();
builder.Services.AddScoped<IQuestionManager, QuestionManager>();
builder.Services.AddScoped<IOptionManager, OptionManager>();
builder.Services.AddScoped<ITenantManager, TenantManager>();
builder.Services.AddScoped<IContactManager, ContactManager>();
builder.Services.AddScoped<IProjectManager, ProjectManager>();
builder.Services.AddScoped<ISessionManager, SessionManager>();
builder.Services.AddScoped<IIdeaManager, IdeaManager>();

builder.Services.AddSingleton<IEmailSender, FakeEmailSender>();

builder.Services.AddLiveMonitoring();

#region Tennants

builder.Services
    .AddTenantContext()
    .AddScoped<TenantMiddleware>();

builder.Services.AddScoped<ITenantResolver, TenantResolver>();

builder.Services
    .AddDefaultIdentity<ApplicationUser>(o => o.SignIn.RequireConfirmedAccount = false)
    .AddUserStore<ApplicationUserStore>()
    .AddSignInManager<MultiTenantSinginManager>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<IpDbContext>();
    
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = ".IP.Auth";
    options.Cookie.SameSite = SameSiteMode.Lax;

    options.Events.OnSigningIn = ctx =>
    {
        var host = ctx.Request.Host.Host.ToLower();
        
        if (host.EndsWith("localtest.me"))
        {
            ctx.CookieOptions.Domain = ".localtest.me";
        }
        else
        {
            ctx.CookieOptions.Domain = null;
        }

        return Task.CompletedTask;
    };
});

#endregion

#region sessions

builder.Services.AddHttpContextAccessor();

builder.Services.AddDistributedPostgreSqlCache(options =>
{
    options.ConnectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.SchemaName = "public";
    options.TableName = "http_sessions";
});

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(2);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<ConversationHistoryService>();
builder.Services.AddScoped<SurveyAnswerService>();
builder.Services.AddScoped<Embeddingservice>();
builder.Services.AddScoped<AiRateLimitService>(sp => new AiRateLimitService(
    sp.GetRequiredService<IDistributedCache>(),
    builder.Configuration.GetValue<int>("AiRateLimit:MaxCallsPerWindow", 20),
    builder.Configuration.GetValue<int>("AiRateLimit:WindowMinutes", 60)
));

// DataProtection: lokaal via bestand, in productie via database
if (useSecretManager)
{
    builder.Services.AddDataProtection()
        .PersistKeysToDbContext<IpDbContext>();
}
else
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(
            Path.Combine(builder.Environment.ContentRootPath, ".keys")));
}

#endregion

#region AI Models

var googleProjectId = builder.Configuration["Google:ProjectId"]
                      ?? throw new InvalidOperationException("Missing Google:ProjectId");
var location         = builder.Configuration["Google:Location"]         ?? "europe-west1";
var embeddingLocation= builder.Configuration["Google:EmbeddingLocation"]         ?? "us-central1";
var endpoint         = builder.Configuration["Google:Endpoint"]         ?? $"{location}-aiplatform.googleapis.com";
var embeddingEndpoint = builder.Configuration["Google:EmbeddingEndpoint"]  ?? 
                        $"{embeddingLocation}-aiplatform.googleapis.com";
var flashLiteModelId = builder.Configuration["Google:Models:FlashLite"] ?? "gemini-2.5-flash-lite";
var flashModelId     = builder.Configuration["Google:Models:Flash"]     ?? "gemini-2.5-flash";
var proModelId       = builder.Configuration["Google:Models:Pro"]       ?? "gemini-2.5-pro";

var euClient = new PredictionServiceClientBuilder { Endpoint = endpoint }.Build();
var usClient = new PredictionServiceClientBuilder { Endpoint = embeddingEndpoint }.Build();

string Ep(string modelId) =>
    EndpointName.FormatProjectLocationPublisherModel(googleProjectId, location, "google", modelId);

builder.Services.AddKeyedSingleton<IChatClient>("flash-lite",
    new GeminiFlashLite(euClient, Ep(flashLiteModelId)));
builder.Services.AddKeyedSingleton<IChatClient>("flash",
    new GeminiFlash(euClient, Ep(flashModelId)));
builder.Services.AddKeyedSingleton<IChatClient>("pro",
    new GeminiPro(euClient, Ep(proModelId)));

builder.Services.AddSingleton<IAIModelProvider, GeminiModelProvider>();
builder.Services.AddSingleton<IEmbeddingProvider, GeminiEmbeddingProvider>();
builder.Services.AddSingleton<AIStrategyResolver>();
builder.Services.AddSingleton<ComplexityAnalyser>();
builder.Services.AddSingleton<ModerationService>();
builder.Services.AddSingleton<AIStrategyFactory>();
builder.Services.AddSingleton<ChatService>();
builder.Services.AddSingleton(usClient);


// Loading prompts
var promptsRoot = Path.GetFullPath(
    builder.Configuration.GetSection("Prompts")["RootPath"] ??
    Path.Combine(builder.Environment.ContentRootPath, "..", "Prompts")
);

Console.WriteLine($"[PromptLoader] Loading prompts from: {promptsRoot}");

builder.Services.AddSingleton(new PromptLoader(promptsRoot));

#endregion

#region Tts

builder.Services.AddSingleton(TextToSpeechClient.Create());
builder.Services.AddSingleton<ITtsProvider, GoogleTtsProvider>();
builder.Services.AddSingleton<TtsService>();

#endregion

#endregion

#region App

var app = builder.Build();

// ForwardedHeaders voor Load Balancer
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedFor | 
                       Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto
});

// Health check voor Load Balancer
app.MapGet("/health", () => Results.Ok("healthy")).ShortCircuit();

app.UseAndMapLiveMonitoring();

using (var scope = app.Services.CreateScope())
{
    var tennantManager = scope.ServiceProvider.GetRequiredService<ITenantManager>();
    var userManager   = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var context        = scope.ServiceProvider.GetRequiredService<IpDbContext>();
    
    if (context.CreateDatabase(dropDatabase: false))
    {
        await TenantSeeder.SeedTennants(context);
        
        await UserSeeder.SeedRoles(roleManager);
        await UserSeeder.SeedUsers(userManager, tennantManager);
        
        await Dataseeder1.Seed(context, tennantManager);
    }
}

app.Lifetime.ApplicationStarted.Register(() =>
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<IpDbContext>();
    db.Database.EnsureCreated(); 
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseSession();
app.UseMiddleware<TenantMiddleware>();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

if (app.Environment.IsDevelopment())
{
    app.UseWebSockets();
    app.UseViteDevelopmentServer(useMiddleware: true);
}

#endregion

app.Run();