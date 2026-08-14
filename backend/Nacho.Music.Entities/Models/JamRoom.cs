namespace Nacho.Music.Entities.Models;

public class JamRoom
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid HostId { get; set; }
    public bool IsActive { get; set; }
    public Guid? CurrentSongId { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public User Host { get; set; } = null!;
    public Song? CurrentSong { get; set; }
}
