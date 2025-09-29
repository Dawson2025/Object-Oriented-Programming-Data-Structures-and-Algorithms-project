using NUnit.Framework;
using System.Diagnostics;
using System;

public class ListPlaylistTests
{
    
    //FUNCTIONALITY TESTS:
    
    private ListPlaylist _playlist;
    private Song _song1;
    private Song _song2;
    private Song _song3;
    private Song _song4;
    private Song _song5;
    private Song _song6;
    private Song _song0;

    [SetUp]
    public void Setup()
    {
        _playlist = new ListPlaylist();
        _song1 = new Song { Title = "Song1", Artist = "Artist1", Length = 3.5 };
        _song2 = new Song { Title = "Song2", Artist = "Artist2", Length = 4.0 };
        _song3 = new Song { Title = "Song3", Artist = "Artist3", Length = 2.5 };
        _song4 = new Song { Title = "Song4", Artist = "Artist4", Length = 3.0 };
        _song5 = new Song { Title = "Song5", Artist = "Artist5", Length = 3.5 };
        _song6 = new Song { Title = "Song6", Artist = "Artist6", Length = 4.0 };
        _song0 = new Song { Title = "Song0", Artist = "Artist0", Length = 0.0 };
    }

    [Test]
    public void AddSong_IncreasesLength_And_CurrentSongIndexLogicWorksWhenAddingForTheFirstTime()
    {
        _playlist.ShowPlaylist();
        _playlist.AddSong(_song1);
        _playlist.ShowPlaylist();
        
        var currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // _song1
        
        Assert.That(_playlist.Length(), Is.EqualTo(1));
        Assert.That(currentSong.Title, Is.EqualTo(_song1.Title));;
    }

    [Test]
    public void RemoveSong_ExistingSong_ReturnsTrue()
    {
        _playlist.AddSong(_song1);
        var result = _playlist.RemoveSong(_song1);
        Assert.That(result, Is.True);
        Assert.That(_playlist.Length(), Is.EqualTo(0));
    }


    //Situation: we remove songs from different positions in the list:
    //Result: the "Current" Song, will stay the current song, 
    //unless the current song is removed, in which case, the current song will increment according to PlayNext logic
    [Test]
    public void RemoveSong_WhenRemovingSongsFromDifferentPositions_CurrentSongLogicIsPerformed()
    {
        
        // Act
        _playlist.ShowPlaylist();
        _playlist.AddSong(_song0);
        _playlist.AddSong(_song1);
        _playlist.AddSong(_song2);
        _playlist.AddSong(_song3);
        _playlist.AddSong(_song4);
        _playlist.AddSong(_song5);
        
        // Show
        _playlist.ShowPlaylist();
        var currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song0
        
        Console.WriteLine("\nplaynext several times");
        // Act
        
        _playlist.PlayNext();
        //Show
        _playlist.ShowPlaylist();
        currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song1
        
        //Act
        _playlist.PlayNext();
        //Show
        _playlist.ShowPlaylist();
        currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song2
        
        //Act
        _playlist.PlayNext();
        //Show
        _playlist.ShowPlaylist();
        currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song3
        
        
        //TESTS: 
        //When you remove songs before the song at the CurrentIndex, 
        //The Current index should still point to the same song as it did before. 
        //Which should be the previous currentIndex - 1
        Console.WriteLine("\nRemoveSong(Song0)");
        _playlist.RemoveSong(_song0);
        _playlist.ShowPlaylist();
        currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song3
        //Test:
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
        
        Console.WriteLine("\nRemoveSong(Song2)");
        _playlist.RemoveSong(_song2);
        //Show:
        _playlist.ShowPlaylist();
        currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song3
        //Test: 
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
        
        
        
        //When you remove songs that come after the CurrentSong,
        //the CurrentIndex should remain unchanged. 
        Console.WriteLine("\nRemoveSong(Song4)");
        _playlist.RemoveSong(_song4);
        //Show:
        _playlist.ShowPlaylist();
        currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song3 
        //Test: 
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));        
        
        
        
        //When you remove the CurrentSong itself, AND it is not the final song in the Playlist,
        //the the CurrentSong should now become the next song down in the playlist
        Console.WriteLine("\nRemoveSong(Song3)");
        _playlist.RemoveSong(_song3);
        //Show:
        _playlist.ShowPlaylist();
        currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song5
        //Test: 
        Assert.That(currentSong.Title, Is.EqualTo(_song5.Title));        


        //We'll add a song here to do our next test case 
        Console.WriteLine("\nAddSong(Song6)");
        _playlist.AddSong(_song6);
        //Show:
        _playlist.ShowPlaylist();
        currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song5
        //Test: 
        Assert.That(currentSong.Title, Is.EqualTo(_song5.Title));        


        //Setting up for the next test 
        Console.WriteLine("\nPlayNext()");
        _playlist.PlayNext();
        //Show:
        _playlist.ShowPlaylist();
        currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song6
        //Test: 
        Assert.That(currentSong.Title, Is.EqualTo(_song6.Title));        


        //when we remove the currentSong iteself AND the CurrentSong is at the end of the playlist
        //the currentIndex should wrap around to the beginning 
        Console.WriteLine("\nRemoveSong(Song6)");
        _playlist.RemoveSong(_song6);
        //Show:
        _playlist.ShowPlaylist();
        currentSong = _playlist.CurrentSong();
        Console.WriteLine($"CurrentSong is {currentSong.Title}");
        //currentSong = _song1
        //Test: 
        Assert.That(currentSong.Title, Is.EqualTo(_song1.Title));        



    }
   

    [Test]
    public void RemoveSong_NonExistingSong_ReturnsFalse()
    {
        var result = _playlist.RemoveSong(_song1);
        Assert.That(result, Is.False);
    }

    [Test]
    public void PlayNext_EmptyPlaylist_ReturnsNull()
    {
        var result = _playlist.PlayNext();
        Assert.That(result, Is.Null);
    }

    [Test]
    public void PlayNext_WithSongs_ReturnsNextSong_And_UpdatesCurrentSongAppropiately()
    {
        _playlist.ShowPlaylist();
        _playlist.AddSong(_song1);
        _playlist.AddSong(_song2);
        _playlist.AddSong(_song3);
        _playlist.ShowPlaylist();
        //index 0
        //song1
        
        var result1 = _playlist.PlayNext();
        _playlist.ShowPlaylist();
        var currentSong1 = _playlist.CurrentSong();
        // index 1
        //song2
        var result2 = _playlist.PlayNext();
        _playlist.ShowPlaylist();
        var currentSong2 = _playlist.CurrentSong();
        //index 2
        //song3
        var result3 = _playlist.PlayNext();
        _playlist.ShowPlaylist();
        var currentSong3 = _playlist.CurrentSong();
        //index 0
        //song1
        
        
        Assert.That(result1.Title, Is.EqualTo(_song2.Title));
        Assert.That(result2.Title, Is.EqualTo(_song3.Title));
        Assert.That(result3.Title, Is.EqualTo(_song1.Title));
        
        Assert.That(currentSong1.Title, Is.EqualTo(_song2.Title));
        Assert.That(currentSong2.Title, Is.EqualTo(_song3.Title));
        Assert.That(currentSong3.Title, Is.EqualTo(_song1.Title));
        
    }

    [Test]
    public void MoveSongUp_FirstSong_ReturnsFalse()
    {
        _playlist.AddSong(_song1);
        _playlist.AddSong(_song2);
        
        var result = _playlist.MoveSongUp(_song1);
        Assert.That(result, Is.False);
        
        
    }

    [Test]
    public void MoveSongDown_LastSong_ReturnsFalse()
    {
        _playlist.AddSong(_song1);
        _playlist.AddSong(_song2);
        
        var result = _playlist.MoveSongDown(_song2);
        Assert.That(result, Is.False);
    }

    [Test]
    public void MoveSongUp_MiddleSongs_ReturnsTrue_And_HandlesCurrentSongLogicWell()
    {
        
        // Act
        _playlist.ShowPlaylist();
        _playlist.AddSong(_song0);
        _playlist.AddSong(_song1);
        _playlist.AddSong(_song2);
        _playlist.AddSong(_song3);
        _playlist.AddSong(_song4);
        _playlist.AddSong(_song5);
        
        // Act
        _playlist.ShowPlaylist();

        _playlist.PlayNext();
        _playlist.ShowPlaylist();
        
        _playlist.PlayNext();
        _playlist.ShowPlaylist();
        
        _playlist.PlayNext();
        _playlist.ShowPlaylist();
        
        
        //MoveUPStart
        
        //TESTING WITH THE SONG ABOVE THE CURRENT SONG
        Console.WriteLine("\nMoveSongUp(Song2)");
        _playlist.MoveSongUp(_song2);
        _playlist.ShowPlaylist();
        
        //current song3
        var currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
        
        _playlist.PlayNext(); // song4
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        var whereSong2ShouldBe = _playlist.PlayNext(); // song2
        
        //reset to song3: 
        _playlist.PlayNext(); // song1
        _playlist.PlayNext(); // song3

        
        Assert.That(whereSong2ShouldBe.Title, Is.EqualTo(_song2.Title));
        
        
        
        
        Console.WriteLine("\nMoveSongDown(Song2)");
        _playlist.MoveSongDown(_song2);
        _playlist.ShowPlaylist();
        
        //current song3
        currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
        
        _playlist.PlayNext(); // song4
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        whereSong2ShouldBe = _playlist.PlayNext(); // song2
        
        //reset to song3: 
        _playlist.PlayNext(); // song3

        
        Assert.That(whereSong2ShouldBe.Title, Is.EqualTo(_song2.Title));


        
        
        
        
        
        
        //TESTING WITH THE SONG BELOW THE CURRENT SONG
        Console.WriteLine("\nMoveSongUp(Song4)");
        _playlist.MoveSongUp(_song4);
        _playlist.ShowPlaylist();
        
        //current song3
        currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
        
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        _playlist.PlayNext(); // song2
        var whereSong4ShouldBe = _playlist.PlayNext(); // song4
        
        //reset to song3: 
        _playlist.PlayNext(); // song3

        
        Assert.That(whereSong4ShouldBe.Title, Is.EqualTo(_song4.Title));


        
        
        
        
        
        Console.WriteLine("\nMoveSongDown(Song4)");
        _playlist.MoveSongDown(_song4);
        _playlist.ShowPlaylist();
        
        //current song3
        currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
       
        
        whereSong4ShouldBe = _playlist.PlayNext(); // song4
        
        //reset to song3: 
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        _playlist.PlayNext(); // song2
        _playlist.PlayNext(); // song3
        
        
        Assert.That(whereSong4ShouldBe.Title, Is.EqualTo(_song4.Title));



        
        
        
        //TESTING WITH THE CURRENT SONG ITSELF
        Console.WriteLine("\nMoveSongUp(Song3)");
        _playlist.MoveSongUp(_song3);
        _playlist.ShowPlaylist();
        
        //current song3
        currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
       
        
        _playlist.PlayNext(); // song2
        _playlist.PlayNext(); // song4
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        var whereSong3ShouldBe = _playlist.PlayNext(); // song3
        
        //we've already reset to song3

        
        Assert.That(whereSong3ShouldBe.Title, Is.EqualTo(_song3.Title));




        
        
        
        
        Console.WriteLine("\nMoveSongDown(Song3)");
        _playlist.MoveSongDown(_song3);
        _playlist.ShowPlaylist();
        
        //current song3
        currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
       
        
        _playlist.PlayNext(); // song4
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        _playlist.PlayNext(); // song2
        whereSong3ShouldBe = _playlist.PlayNext(); // song3
        
        //we've already reset to song3

        
        Assert.That(whereSong3ShouldBe.Title, Is.EqualTo(_song3.Title));
       
        
        //MoveUPDone


    }

    [Test]
    public void MoveSongDown_MiddleSong_ReturnsTrue_And_HandlesCurrentSongLogicWell()
    {
            
        // Act
        _playlist.ShowPlaylist();
        _playlist.AddSong(_song0);
        _playlist.AddSong(_song1);
        _playlist.AddSong(_song2);
        _playlist.AddSong(_song3);
        _playlist.AddSong(_song4);
        _playlist.AddSong(_song5);
        
        // Act
        _playlist.ShowPlaylist();

        _playlist.PlayNext();
        _playlist.ShowPlaylist();
        
        _playlist.PlayNext();
        _playlist.ShowPlaylist();
        
        _playlist.PlayNext();
        _playlist.ShowPlaylist();
        
        
        //MoveDownStart
        
        //TESTING WITH THE SONG ABOVE THE CURRENT SONG
        Console.WriteLine("\nMoveSongDown(Song2)");
        _playlist.MoveSongDown(_song2);
        _playlist.ShowPlaylist();
        
        //current song3
        var currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
        
        
        //Test location of song moved
        var whereSong2ShouldBe = _playlist.PlayNext(); // song2
        
        //reset to song3: 
        _playlist.PlayNext(); // song4
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        _playlist.PlayNext(); // song3
        
        
        Assert.That(whereSong2ShouldBe.Title, Is.EqualTo(_song2.Title));
        
        
        
        
        Console.WriteLine("\nMoveSongUp(Song2)");
        _playlist.MoveSongUp(_song2);
        _playlist.ShowPlaylist();
        
        //current song3
        currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
        
        //test location of song moved
        
        _playlist.PlayNext(); // song4
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        whereSong2ShouldBe = _playlist.PlayNext(); // song2
        
        //reset to song3: 
        _playlist.PlayNext(); // song3
        
        
        Assert.That(whereSong2ShouldBe.Title, Is.EqualTo(_song2.Title));


        
        
        
        
        
        
        //TESTING WITH THE SONG BELOW THE CURRENT SONG
        Console.WriteLine("\nMoveSongDown(Song4)");
        _playlist.MoveSongDown(_song4);
        _playlist.ShowPlaylist();
        
        //current song3
        currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
        
        //test location of song moved
        
        _playlist.PlayNext(); // song5
        var whereSong4ShouldBe = _playlist.PlayNext(); // song4
        
        //reset to song3: 
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        _playlist.PlayNext(); // song2
        _playlist.PlayNext(); // song3
        
        
        Assert.That(whereSong4ShouldBe.Title, Is.EqualTo(_song4.Title));


        
        
        
        
        
        Console.WriteLine("\nMoveSongUp(Song4)");
        _playlist.MoveSongUp(_song4);
        _playlist.ShowPlaylist();
        
        //current song3
        currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
       
        
        whereSong4ShouldBe = _playlist.PlayNext(); // song4
        
        //reset to song3: 
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        _playlist.PlayNext(); // song2
        _playlist.PlayNext(); // song3
        
        
        Assert.That(whereSong4ShouldBe.Title, Is.EqualTo(_song4.Title));



        
        
        
        //TESTING WITH THE CURRENT SONG ITSELF
        Console.WriteLine("\nMoveSongDown(Song3)");
        _playlist.MoveSongDown(_song3);
        _playlist.ShowPlaylist();
        
        //current song3
        currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
       
        
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        _playlist.PlayNext(); // song2
        _playlist.PlayNext(); // song4
        var whereSong3ShouldBe = _playlist.PlayNext(); // song3
        
        //we've already reset to song3
        
        
        Assert.That(whereSong3ShouldBe.Title, Is.EqualTo(_song3.Title));




        
        
        
        
        Console.WriteLine("\nMoveSongUp(Song3)");
        _playlist.MoveSongUp(_song3);
        _playlist.ShowPlaylist();
        
        //current song3
        currentSong =  _playlist.CurrentSong(); 
        Console.WriteLine($"CurrentSong is {currentSong.Title}"); // current _song3
        Assert.That(currentSong.Title, Is.EqualTo(_song3.Title));
       
        //test location of moved song
        
        _playlist.PlayNext(); // song4
        _playlist.PlayNext(); // song5
        _playlist.PlayNext(); // song0
        _playlist.PlayNext(); // song1
        _playlist.PlayNext(); // song2
        whereSong3ShouldBe = _playlist.PlayNext(); // song3
        
        //we've already reset to song3
        
        
        Assert.That(whereSong3ShouldBe.Title, Is.EqualTo(_song3.Title));
        
        
        //MoveUPDone
    }
    
    
    [Test]
    public void ShowPlaylist()
    {
        
        // Arrange
        var originalOutput = Console.Out; // Save the original output
        var stringWriter = new StringWriter();
        Console.SetOut(stringWriter);

        try
        {
            _playlist.AddSong(_song1);
            _playlist.AddSong(_song2);
            _playlist.AddSong(_song3);
            

            // Act
            _playlist.ShowPlaylist();

            // Assert
            string expectedOutput = string.Join(Environment.NewLine, new[]
            {
            "",
            "Current Playlist:",
            "► 1. Song1 - Artist1 (3.50)",
            "  2. Song2 - Artist2 (4.00)",
            "  3. Song3 - Artist3 (2.50)",
            ""
            });

            string actualOutput = stringWriter.ToString();
            
            // Normalize both to \n for cross-platform safety
            expectedOutput = expectedOutput.Replace("\r\n", "\n");
            actualOutput = actualOutput.Replace("\r\n", "\n");
            
            Assert.AreEqual(expectedOutput, actualOutput);
            _playlist.RemoveSong(_song1);
            _playlist.RemoveSong(_song2);
            _playlist.RemoveSong(_song3);
            
        }
        finally
        {
            // Restore the original output
            Console.SetOut(originalOutput);
        }
        
        _playlist.AddSong(_song1);
        _playlist.AddSong(_song2);
        _playlist.AddSong(_song3);
        
        _playlist.ShowPlaylist();
       


    }
  
    
    
    
    
    //PERFORMANCE TESTS:
    
    
    
    
    
   
    
    
     [Test]
    public void TestAddSongToStartPerformance()
    {
        var playlist = new ListPlaylist();
        var stopwatch = new Stopwatch();
        int operations = 10000;
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            //playlist.ShowPlaylist();
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 }, -1);
        }
        
        //playlist.ShowPlaylist();

        stopwatch.Stop();
        Console.WriteLine($"AddSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    
   
    [Test]
    public void TestAddSongToMiddlePerformance()
    {
        var playlist = new ListPlaylist();
        var stopwatch = new Stopwatch();
        int operations = 10000;
        int middleOfSongsList = -1;
        
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            //playlist.ShowPlaylist();

            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 }, middleOfSongsList);
            
            
            middleOfSongsList = (Convert.ToInt32(playlist.Length() / 2)) - 1;
            

        }
        
        //playlist.ShowPlaylist();

        stopwatch.Stop();
        Console.WriteLine($"AddSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    
    [Test]
    public void TestAddSongToEndPerformance()
    {
        var playlist = new ListPlaylist();
        var stopwatch = new Stopwatch();
        int operations = 10000;
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {

            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
            
            //playlist.ShowPlaylist();

        }
        stopwatch.Stop();
        Console.WriteLine($"AddSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    
    [Test]
    public void TestRemoveSongFromBeginningPerformance()
    {
        var playlist = new ListPlaylist();
        int operations = 10000;
        // Add songs first so we can remove them
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        
        //playlist.ShowPlaylist();

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            //playlist.ShowPlaylist();

            playlist.RemoveSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        //playlist.ShowPlaylist();

        stopwatch.Stop();
        Console.WriteLine($"RemoveSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestRemoveSongFromMiddlePerformance()
    {
        var playlist = new ListPlaylist();
        int operations = 10000;
        // Add songs first so we can remove them
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        
        //playlist.ShowPlaylist();

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        //if the operations number is even: 
        if (operations % 2 == 0)
        {
            int operationsHalfIndex = Convert.ToInt32(operations / 2) - 1;
            int minus = 0;
            int plus = 1;
            while (playlist.Length() > 0)
            {
                //playlist.ShowPlaylist();

                playlist.RemoveSong(new Song() { Title = $"Song{operationsHalfIndex - minus}", Artist = "Test", Length = 3.0 });
                playlist.RemoveSong(new Song() { Title = $"Song{operationsHalfIndex + plus}", Artist = "Test", Length = 3.0 });
                minus++;
                plus++;
            }
        }
        else
        //else if it is odd: 
        {
            int operationsHalfIndex = Convert.ToInt32(operations / 2);
            
            //playlist.ShowPlaylist();

            playlist.RemoveSong(new Song() { Title = $"Song{operationsHalfIndex}", Artist = "Test", Length = 3.0 });
            
            int minus = 1;
            int plus = 1;
            while (playlist.Length() > 0)
            {
                //playlist.ShowPlaylist();

                playlist.RemoveSong(new Song() { Title = $"Song{operationsHalfIndex - minus}", Artist = "Test", Length = 3.0 });
                
                //playlist.ShowPlaylist();

                playlist.RemoveSong(new Song() { Title = $"Song{operationsHalfIndex + plus}", Artist = "Test", Length = 3.0 });
                minus++;
                plus++;
            }

        }
        //playlist.ShowPlaylist();

        stopwatch.Stop();
        Console.WriteLine($"RemoveSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
        
    }
    
    [Test]
    public void TestRemoveSongFromEndPerformance()
    {
        var playlist = new ListPlaylist();
        int operations = 10000;
        // Add songs first so we can remove them
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = Convert.ToInt32(operations - 1); i >= 0; i--)
        {
            //playlist.ShowPlaylist();

            playlist.RemoveSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        //playlist.ShowPlaylist();

        stopwatch.Stop();
        Console.WriteLine($"RemoveSong: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    
    
    

    [Test]
    public void TestPlayNextPerformance()
    {
        var playlist = new ListPlaylist();
        int operations = 10000;
        // Add songs first so we can play them
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        for (int i = 0; i < operations; i++)
        {
            playlist.PlayNext();
        }
        stopwatch.Stop();
        Console.WriteLine($"PlayNext: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestMoveSongUpPerformance()
    {
        var playlist = new ListPlaylist();
        int operations = 10000;
        // Add songs first so we can move them
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        
        //playlist.ShowPlaylist();

        for (int i = 1; i < operations; i++)
        {
            playlist.MoveSongUp(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
            
            //playlist.ShowPlaylist();
        }
        
        playlist.MoveSongUp(new Song() { Title = "Song0", Artist = "Test", Length = 3.0 });

        //playlist.ShowPlaylist();

        stopwatch.Stop();
        Console.WriteLine($"MoveSongUp: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
    }

    [Test]
    public void TestMoveSongDownPerformance()
    {
        var playlist = new ListPlaylist();
        int operations = 10000;
        // Add songs first so we can move them
        for (int i = 0; i < operations; i++)
        {
            playlist.AddSong(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
        }
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        
        //playlist.ShowPlaylist();
    
        
        playlist.MoveSongDown(new Song() { Title = $"Song{operations - 2}", Artist = "Test", Length = 3.0 });
        
        //playlist.ShowPlaylist();
        
        playlist.MoveSongDown(new Song() { Title = $"Song{operations - 1}", Artist = "Test", Length = 3.0 });

        //playlist.ShowPlaylist();

        for (int i = 0; i < (operations - 2); i++)
        {
            playlist.MoveSongDown(new Song() { Title = $"Song{i}", Artist = "Test", Length = 3.0 });
            
            //playlist.ShowPlaylist();

        }
        stopwatch.Stop();
        Console.WriteLine($"MoveSongDown: {stopwatch.ElapsedMilliseconds} ms for {operations} operations");
        

    }

}