namespace Nacho.Music.Entities.Models;

public class User
{
    public Guid Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
    public ICollection<JamRoom> HostedJamRooms { get; set; } = new List<JamRoom>();
}
