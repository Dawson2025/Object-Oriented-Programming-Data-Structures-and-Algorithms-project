public class LinkedListPlaylist : IPlaylist
{
    private Node? _head = null;
    private Node? _tail = null;
    private Node? _currentSong = null;
    private int _count = 0;

    // Internal Node class to represent each song in the playlist
    public class Node
    {
        public Node? Next { get; set; }
        public Node? Prev { get; set; }
        public Song Data { get; }

        public Node(Song song)
        {
            Data = song;
        }
    }

    public LinkedListPlaylist()
    {
        _head = null;
        _tail = null;
        _currentSong = null;
        _count = 0;
    }
    //adds a new song to the linked list, and if a position is given,
    //it will add the song at the "index" found after that position
    // for example, if you input -1, it will input the song at "index" 0
    // if you input 3, it will input the song at "index" 4
    public void AddSong(Song song, int? position = null)
    {
        var newNode = new Node(song);

        // If list is empty
        if (_head == null)
        {
            _head = newNode;
            _tail = newNode;
            _currentSong = newNode;
            _count++;
            return;
        }

        // If no position specified, or position is out of range, add to end
        if (!position.HasValue || position.Value >= _count)
        {
            newNode.Prev = _tail;
            _tail.Next = newNode;
            _tail = newNode;
        }
        // Add at beginning
        else if (position.Value == -1)
        {
            newNode.Next = _head;
            _head.Prev = newNode;
            _head = newNode;
        }
        // Add at the "index" found after the position "index" you gave
        else
        {
            //example input with position.Value = 3:
            //Node0
            Node current = _head;
            //i = 0; Node1
            //i = 1; Node2
            //i = 2; Node3
            //stops at i = 3, because 3 is not less than 3
            //Final node: Node3
            for (int i = 0; i < position.Value; i++)
            {
                current = current.Next;
            }
            
            // Insert after current
            var nextNode = current.Next;
            
            //newnode comes after current and before nextNode
            //in relation to newnode: current is previous, and nextNode is next
            newNode.Prev = current;
            newNode.Next = nextNode;
            
            //newnode is after(next from) current
            //and newnode is before(prev) nextNode
            current.Next = newNode;
            nextNode.Prev = newNode;
        }

        _count++;
        
        // If this is the first song added, make it current
        if (_currentSong == null)
        {
            _currentSong = newNode;
        }
    }

    public bool RemoveSong(Song song)
    {
        Node? current = _head;

        while (current != null)
        {
            if (Song.TitleArtistComparer.Equals(current.Data, song))
            {
                // Handle removing _currentSong
                //if the song we are going to remove is the song the _currentSong is on, 
                if (current == _currentSong)
                {
                    //Set _currentSong to the next song
                    // unless there is no next song(we've reached the end)
                    // in which case, set _currentSong to the start (the _head).
                    _currentSong = current.Next ?? _head;
                }

                // Handle removing head
                //if the node we are removing is the head:
                if (current == _head)
                {
                    //set the next node from current to head
                    _head = current.Next;
                    //then, if that next node that we have made the new head is not null:
                    if (_head != null)
                        //set the head.Prev to null, since the head shouldn't have a .Prev.
                        _head.Prev = null;
                }
                // Handle removing tail
                else if (current == _tail)
                {
                    _tail = current.Prev;
                    if (_tail != null)
                        _tail.Next = null;
                }
                // Handle removing from middle
                //we're gonna get rid of the current in the middle, so 
                //the one previous needs to point forward to the one that comes next
                //and the one after needs to point backwards to the one before
                else
                {
                    current.Prev.Next = current.Next;
                    current.Next.Prev = current.Prev;
                }

                _count--;
                return true;
            }
            current = current.Next;
        }
        return false;
    }

    public Song PlayNext()
    {
        // if playlist is empty, return null
        if (_head == null)
            return null;

        //if _currentSong is null, make the _head the _current song
        if (_currentSong == null)
        {
            _currentSong = _head;
        }
        //if _currentSong is not null: 
        else
        {
            // make the next node be the _currentSong node
            // unless there is no next node
            // in which case, make the _currentSong the _head/the song at the beginning
            _currentSong = _currentSong.Next ?? _head;
        }

        return _currentSong.Data;
    }
    
    public bool MoveSongUp(Song song)
    {
        Node? current = _head;

        // Traverse through the Linked List until you find the song that matches in properties
        while (current != null && !Song.TitleArtistComparer.Equals(current.Data, song))
        {
            current = current.Next;
        }

        // If song not found or it's already at the start
        if (current == null || current == _head)
        {
            return false;
        }

        // Get the previous node
        Node prevNode = current.Prev;

        // Update surrounding links
        //if the node before our current node is the head, 
        //example input: we have 5 songs, and want to move song 2 up, 
        //so we want to swap song 1 and song 2 positions 
        //song 1 is the head, so since we are putting the song 2 node in that position
        //the song 2 node will now be our head
        if (prevNode == _head)
        {
            _head = current;
        }
        //if the Previous Node to current is not the head, 
        //example with input: we have 5 songs, and want to move song 4 up. 
        //so we want to swap song 3 and song 4 positions 
        //right now song 2's pointer points to song 3. 
        //we need it to point to song 4. 
        //so prevNode.Prev gives us song 2.
        //We want to set its pointer to the current node, which is song 4's node
        else
        {
            prevNode.Prev.Next = current;
        }

        //if we want to move the tail song up:
        // example with input: 
        // we have 5 songs, and want to move song 5 up. 
        // so we want to swap song 4 and song 5 positions
        // right now, song 5 is the head, but since we want to swap them, 
        // song 4 will become the head.
        // so since song 4 is the prevNode to our current song 5, 
        // we'll make our prevNode our new tail.
        if (current == _tail)
        {
            _tail = prevNode;
        }
        else
        //if the song we want to move up is not the tail: 
        //example with input: 
        // we have 5 songs, and want to move song 4 up. 
        // so we want to swap song 4 and song 3.
        // right now song 5 points backwards to song 4. 
        // since we're goint to swap 4 with 3 in order of traversal, 
        // 5 will point to 3 instead
        // if 4 is our current node, 5 is our next node
        // so we need our nextNode's Prev pointer to point to our prevNode, which is 3
        {
            current.Next.Prev = prevNode;
        }

        // Swap the nodes
        Node? currentNext = current.Next;
        current.Next = prevNode;
        current.Prev = prevNode.Prev;
        prevNode.Next = currentNext;
        prevNode.Prev = current;

        return true;
    }

    

    public bool MoveSongDown(Song song)
    {
        Node? current = _head;

        // Traverse through the Linked List until you find the song that matches in properties
        while (current != null && !Song.TitleArtistComparer.Equals(current.Data, song))
        {
            current = current.Next;
        }

        // If song not found or it's already at the end
        if (current == null || current == _tail)
        {
            return false;
        }

        // Get the next node
        Node nextNode = current.Next;

        // Update surrounding links
        if (current == _head)
        {
            _head = nextNode;
        }
        else
        {
            current.Prev.Next = nextNode;
        }

        if (nextNode == _tail)
        {
            _tail = current;
        }
        else
        {
            nextNode.Next.Prev = current;
        }

        // Swap the nodes
        //example with input: 
        // we have 5 songs, and want to move song 2 down. 
        // so we want to swap song 2 and song 3 positions
        Node? currentPrev = current.Prev;
        
        //take care of 2(current)
        
        //2's new next:
        //2 is going to take 3's place in traversal order,
        //so 2's next points to 3's next 
        current.Next = nextNode.Next;
        
        //2's new prev:
        //2 is now going to come after 3
        //so 2's prev points to 3
        current.Prev = nextNode;
        
        
        //take care of 3(nextNode)
        
        //3's new next:
        //2 is coming after 3
        //so 3's next points to 2
        nextNode.Next = current;
        
        //3's new prev:
        //Now, in place of 2 coming after 1, 3 will come after 1,
        //so 3's prev points backwards to 1
        nextNode.Prev = currentPrev;

        return true;
    }

    public void ShowPlaylist()
    {
        Console.WriteLine(); // blank line
        Console.WriteLine("Current Playlist:");
        
        if (_count == 0)
        {
            Console.WriteLine("(Empty)");
            return;
        }

        Node? current = _head;
        int songNumber = 1;
        
        while (current != null)
        {
            string currentMarker = (current == _currentSong) ? "►" : " ";
            string formattedLength = current.Data.Length.ToString("F2");
            
            Console.WriteLine($"{currentMarker} {songNumber}. {current.Data.Title} - " +
                            $"{current.Data.Artist} ({formattedLength})");
            
            current = current.Next;
            songNumber++;
        }
        
    }

    public int Length()
    {
        return _count;
    }

    public Song? CurrentSong()
    {
        return _currentSong?.Data;
    }
}