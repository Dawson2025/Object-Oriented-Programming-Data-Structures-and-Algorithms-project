public class Song
{
    public string Title { get; set; }
    public double Length { get; set; }
    public string Artist { get; set; }

    private sealed class TitleArtistEqualityComparer : IEqualityComparer<Song>
    {
        public bool Equals(Song? x, Song? y)
        {
            if (ReferenceEquals(x, y)) return true;
            if (x is null) return false;
            if (y is null) return false;
            if (x.GetType() != y.GetType()) return false;
            return x.Title == y.Title && x.Artist == y.Artist;
        }

        public int GetHashCode(Song obj)
        {
            return HashCode.Combine(obj.Title, obj.Artist);
        }
    }

    public static IEqualityComparer<Song> TitleArtistComparer { get; } = new TitleArtistEqualityComparer();
}