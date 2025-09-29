public class ListPlaylist : IPlaylist
{
    // Store our list of songs and keep track of which song is currently playing
    private readonly List<Song> songList = new List<Song>();
    private int currentSongIndex = -1; // -1 means no song is currently selected
    
    // to make this functions similarly to the same method found in the linked list implementation, 
    //when you input the position, it will insert at the index found after that position
    //so for example, if you input -1 at the position, it will insert at index 0. 
    //and if you input 3, it will insert it at index 4.
    public void AddSong(Song song, int? position = null)
    {
        // If position is specified, and is "in range" to relate to our indexes, insert at the index after that position
        if (position.HasValue && position >= -1 && position.Value < songList.Count)
        {
            songList.Insert((position.Value + 1), song);
        
            // Adjust currentSongIndex if insertion happened before it
            if (currentSongIndex >= (position.Value + 1))
            {
                currentSongIndex++;
            }
        }
        else
        //otherwise, add to the end of the list
        {
            songList.Add(song);
        }
    
        // If this is the first song, make it the current song
        if (currentSongIndex == -1)
            PlayNext();
    }

    public int ReturnCurrentIndex()
    {
        return currentSongIndex;
    }
    
    public Song PlayNext()
    {
        // If playlist is empty, we can't play anything
        if (songList.Count == 0)
            return null;

        // Move to next song
        // Use modulo to handle wrapping around to the beginning
        currentSongIndex = (currentSongIndex + 1) % songList.Count;

        // Return the current song
        return songList[currentSongIndex];
    }

    public bool MoveSongUp(Song songToMove)
    {
        // Find where this song is in our list
        int songIndex = FindSongInList(songToMove);

        // Can't move up if song is not found(FindSongInList returned -1) or already at the top (the index == 0)
        if (songIndex <= 0)
            return false;

        // Swap this song with the one above it
        SwapSongs(songIndex, songIndex - 1);
        
        //adjust currentSongIndex if needed
        if (currentSongIndex == songIndex)
            currentSongIndex--;
        else if (currentSongIndex == songIndex - 1)
            currentSongIndex++;

        return true;
    }

    public bool MoveSongDown(Song songToMove)
    {
        // Find where this song is in our list
        int songIndex = FindSongInList(songToMove);

        // Can't move down if song is not found or already at the bottom
        if (songIndex < 0 || songIndex >= songList.Count - 1)
            return false;

        // Swap this song with the one below it
        SwapSongs(songIndex, songIndex + 1);
        
        //adjust currentSongIndex if needed
        if (currentSongIndex == songIndex)
            currentSongIndex++;
        else if (currentSongIndex == songIndex + 1)
            currentSongIndex--;
        
        return true;
    }

    // Helper method to find a song in our list
   
    private int FindSongInList(Song songToFind)
    {
        return songList.FindIndex(s => Song.TitleArtistComparer.Equals(s, songToFind));
    }

    // Helper method to swap two songs in our list
    private void SwapSongs(int position1, int position2)
    {
        Song temporarySong = songList[position1];
        songList[position1] = songList[position2];
        songList[position2] = temporarySong;
    }

    public bool RemoveSong(Song songToRemove)
    {
        int songIndex = FindSongInList(songToRemove);
            
        // if song is found(is not -1), and is within the list bounds(from 0 <= x < songList.Count)
        if (0 <= songIndex && songIndex < songList.Count)
        {
            //remove the song
            songList.RemoveAt(songIndex);
            
            
            // Adjust currentSongIndex if needed
            if (songList.Count == 0)
            {
                currentSongIndex = -1;
            }
            else if (songIndex == currentSongIndex)
            {
                // If the current song is being removed, move to the next one (wrap with modulo)
                currentSongIndex = songList.Count == 0 ? -1 : songIndex % songList.Count;
            }
            else if (songIndex < currentSongIndex)
            {
                // If removed song was before current, shift index left
                currentSongIndex--;
            }

            return true;
        }
        return false;
    }

    public void ShowPlaylist()
    {
        if (songList.Count == 0)
        {
            Console.WriteLine("Playlist is empty");
            return;
        }

        Console.WriteLine(); // Fix newline handling here
        Console.WriteLine("Current Playlist:");
        for (int i = 0; i < songList.Count; i++)
        {
            string currentSongMarker = (i == currentSongIndex) ? "► " : "  ";
            Console.WriteLine($"{currentSongMarker}{i + 1}. {songList[i].Title} - {songList[i].Artist} ({songList[i].Length:F2})");
        }
    }


    public int Length()
    {
        return songList.Count;
    }

    public Song? CurrentSong()
    {
        if (currentSongIndex >= 0 && currentSongIndex < songList.Count)
            return songList[currentSongIndex];
        else
            return null;    }
}
