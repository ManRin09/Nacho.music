using Microsoft.EntityFrameworkCore;
using Nacho.Music.BLL.Interfaces;
using Nacho.Music.BLL.Services;
using Nacho.Music.DAL.Data;
using Nacho.Music.DAL.Interfaces;
using Nacho.Music.DAL.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ── DbContext ────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Dependency Injection: DAL ────────────────────────────────
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPlaylistRepository, PlaylistRepository>();
builder.Services.AddScoped<ISongRepository, SongRepository>();
builder.Services.AddScoped<IJamRoomRepository, JamRoomRepository>();
builder.Services.AddScoped<IGoogleDriveRepository, GoogleDriveRepository>();

// ── Dependency Injection: BLL ────────────────────────────────
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPlaylistService, PlaylistService>();
builder.Services.AddScoped<ISongService, SongService>();
builder.Services.AddScoped<IJamRoomService, JamRoomService>();
builder.Services.AddScoped<ISyncService, SyncService>();

// ── CORS ─────────────────────────────────────────────────────
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ── Controllers & Swagger ────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ── Middleware Pipeline ──────────────────────────────────────
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
