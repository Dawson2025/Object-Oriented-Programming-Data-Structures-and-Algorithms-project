using System;
using System.Collections.Generic;

public class DictionaryPlaylist : IPlaylist
{
    private Dictionary<string, int> titleToIndex;
    private Dictionary<int, Song> indexToSong;
    private int currentIndex;
    
    public DictionaryPlaylist()
    {
        titleToIndex = new Dictionary<string, int>();
        indexToSong = new Dictionary<int, Song>();
        currentIndex = 0;
    }

    public void AddSong(Song song, int? position = null)
    {
        //if we already have the song in the playlist, just return, we don't need to add it again.
        if (titleToIndex.ContainsKey(song.Title))
            return;
        
        //we are going to make the insertIndex come after the last index. to "add it to the end"
        int insertIndex = indexToSong.Count;

        //now add the respective keys and values to our dictionaries.
        indexToSong[insertIndex] = song;
        titleToIndex[song.Title] = insertIndex;
        
        // If this is the first song, make it the current song
        if (currentIndex == -1)
            PlayNext();
    }

    //remove the song we specify from the playlist. 
    //if the currently playing song is still in the list, keep that as the one we are currently playing
    //if the currently playing song is removed, set the current song to the one after it
    public bool RemoveSong(Song songToRemove)
    {
        //if the song isn't in our playlist, return false. 
        //we can also use this TryGetValue function to get an out variable, which is the value, 
        //or in this case, the index. 
        if (!titleToIndex.TryGetValue(songToRemove.Title, out int indexToRemove))
            return false;
        
        //now shift everything in the dictionaries accordingly
        var lastIndex = indexToSong.Count - 1;

        for (int i = indexToRemove; i < lastIndex; i++)
        {
            var nextSong = indexToSong[i + 1]; // Get the song we're shifting left
            indexToSong[i] = nextSong;         // Move song left in indexToSong
            titleToIndex[nextSong.Title] = i;  // Update the index in titleToIndex
        }

        // Remove the now-unused parts of the dictionaries 
        indexToSong.Remove(lastIndex);
        titleToIndex.Remove(songToRemove.Title);
        
        

       

        // Adjust currentIndex if needed
        if (indexToRemove == currentIndex)
        {
            // If playlist is now empty, reset
            if (indexToSong.Count == 0)
            {
                currentIndex = -1;
            }
            // Otherwise, try to move to the next available song
            else if (indexToRemove >= indexToSong.Count)
            {
                currentIndex = 0; // Wrap to start
            }
            else
            {
                currentIndex = indexToRemove; // Next song took this index
            }
        }
        //if removing a song that comes before,
        //subtract the currentIndex accordingly to keep it pointing to the same song
        else if (indexToRemove < currentIndex)
        {
            currentIndex--;
        }
        
        
        
        
        // // Adjust currentIndex if needed
        // if (indexToRemove == currentIndex)
        // {
        //     // If removing the current song, and after removing, the playlist is empty, set the index to -1
        //     // else: move to the next one, wrapping to start if needed
        //     currentIndex = indexToSong.Count == 0 ? -1 : (indexToRemove) % indexToSong.Count;
        // }
        // //if removing a song that comes before,
        // //subtract the currentIndex accordingly to keep it pointing to the same song
        // else if (indexToRemove < currentIndex)
        // {
        //     currentIndex--;
        // }
        //
        
        
        return true;
        
    }

    public Song PlayNext()
    {
        if (indexToSong.Count == 0)
            return null;

        currentIndex = (currentIndex + 1) % indexToSong.Count;
        return indexToSong[currentIndex];
    }

 

 

    public bool MoveSongUp(Song song)
    {
        //if the song isn't in the dictionary, or it is at the top, return false
        if (!titleToIndex.TryGetValue(song.Title, out int index) || index == 0)
            return false;

        int aboveIndex = index - 1;
        var aboveSong = indexToSong[aboveIndex];

        // Swap with song at index - 1
        indexToSong[index] = aboveSong;
        indexToSong[aboveIndex] = song;

        titleToIndex[song.Title] = aboveIndex;
        titleToIndex[aboveSong.Title] = index;

        //  Adjust currentIndex if needed
        if (currentIndex == index)
            currentIndex--; // current song moved up
        else if (currentIndex == aboveIndex)
            currentIndex++; // current song was swapped with the one that moved up

        return true;
    }
    
    public bool MoveSongDown(Song song)
    {
        //if the song isn't in our playlist or if it is at the bottom, return false
        if (!titleToIndex.TryGetValue(song.Title, out int index) || index >= indexToSong.Count - 1)
            return false;

        //get the song we are going to swap it with
        int nextIndex = index + 1;

        var songBelow = indexToSong[nextIndex];

        // Swap with song below it
        indexToSong[nextIndex] = song;
        indexToSong[index] = songBelow;

        titleToIndex[song.Title] = nextIndex;
        titleToIndex[songBelow.Title] = index;

        //  Adjust currentIndex if needed
        if (currentIndex == index)
            currentIndex++; // current song moved down
        else if (currentIndex == nextIndex)
            currentIndex--; // current song was swapped with the one that moved down


        return true;
    }


    public void ShowPlaylist()
    {
        Console.WriteLine();
        Console.WriteLine("Current Playlist:");
        for (int i = 0; i < indexToSong.Count; i++)
        {
            var song = indexToSong[i];
            string marker = (i == currentIndex) ? "►" : " ";
            Console.WriteLine($"{marker} {i + 1}. {song.Title} - {song.Artist} ({song.Length:0.00})");
        }
    }

    public int Length()
    {
        return indexToSong.Count;
    }

   
    
    //for testing: 
    public Song? CurrentSong()
    {
        if (currentIndex >= 0 && currentIndex < indexToSong.Count)
            return indexToSong[currentIndex];
        else
            return null;
    }
   
}
