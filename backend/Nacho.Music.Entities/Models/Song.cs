namespace Nacho.Music.Entities.Models;

public class Song
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Artist { get; set; }
    public int? DurationSecs { get; set; }
    public string? DriveFileId { get; set; }
    public Guid PlaylistId { get; set; }
    public int TrackOrder { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation properties
    public Playlist Playlist { get; set; } = null!;
}
