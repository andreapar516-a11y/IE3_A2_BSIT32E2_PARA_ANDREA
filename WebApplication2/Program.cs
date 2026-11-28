
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System.Text.Json;
using IE3_P1.Data;
using IE3_P1.Repositories;

var builder = WebApplication.CreateBuilder(args);

// SQLite Database
builder.Services.AddDbContext<SqliteDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Controllers and JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy =
            JsonNamingPolicy.CamelCase;
    });

// Subject Repository
builder.Services.AddScoped<ISubjectsRepository, SubjectsRepository>();

var app = builder.Build();

// Static files
app.UseDefaultFiles();
app.UseStaticFiles();

// Repository root wwwroot
var repoRootWwwroot = Path.GetFullPath(
    Path.Combine(app.Environment.ContentRootPath, "..", "wwwroot"));

if (Directory.Exists(repoRootWwwroot))
{
    app.UseDefaultFiles(new DefaultFilesOptions
    {
        FileProvider = new PhysicalFileProvider(repoRootWwwroot),
        DefaultFileNames = new List<string>
        {
            "instructions.html",
            "index.html",
            "index.htm",
            "default.html",
            "default.htm"
        }
    });

    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(repoRootWwwroot)
    });
}

// Middleware
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();

// API Controllers
app.MapControllers();

// Instructions API
app.MapGet("/api/instructions", (IWebHostEnvironment env) =>
{
    var instructionsDir = Path.GetFullPath(
        Path.Combine(env.ContentRootPath, "..", "Instructions"));

    var files = new List<InstructionFile>();

    if (Directory.Exists(instructionsDir))
    {
        files = Directory.EnumerateFiles(
                instructionsDir, "*.md", SearchOption.TopDirectoryOnly)
            .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
            .Select(path => new InstructionFile(
                Path.GetFileName(path)!,
                File.ReadAllText(path)))
            .ToList();
    }

    return Results.Ok(files);
});

app.Run();

record InstructionFile(string Name, string Content);
