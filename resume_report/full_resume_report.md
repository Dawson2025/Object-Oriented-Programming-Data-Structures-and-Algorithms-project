# Playlist Report

## Background and context:
The following report explains the implementation and performance of a playlist feature based off of an interface that was given to us.
After going over the details of their implementation and performance, as well as their strengths and weaknesses in comparison to one another, recommendations will be made regarding which implementation would be best to use for this kind of feature

## Implementation and performance of the playlist with an Array / List
### Implementation Details
- I Used C#'s built-in `List<T>` collection for storing songs
- I Implemented all required operations maintaining O(1) to O(n) complexity
- I was able to create the sub-features using a counter to keep track of the index of the current song I was on
- Since the counter is public, when I increment, or change the number of the "currentIndex", then it will change the object that will be returned when I return whatever object is at SongList(currentIndex)
- I can then manipulate what the current index using modular arithmetic is to achieve the playnext sub-feature.
- For the moveup and movedown operations, I was able to use a common 'comparer' method in the Song class to check if the song object I was currently iterating on had the same properties as the object I gave, and return the index the match is found at.
- Then with this, I could put the song at a certain index into the index above or below it, and put the object found at the index above or below it into my chosen index.


  ### ListPlaylist Performance Summary

| Operation                  | Time Complexity | 100 Ops | 1,000 Ops | 10,000 Ops | 100,000 Ops | Reason                                                                                                                                                                                                                                                                                                                      |
|----------------------------|-----------------|---------|-----------|------------|-------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| `AddSong (to start)`       | O(n)            | 0 ms    | 0 ms      | 13 ms      | 1,080 ms    | All elements must shift one position right                                                                                                                                                                                                                                                                                  |
| `AddSong (to middle)`      | O(n)            | 0 ms    | 0 ms      | 7 ms       | 531 ms      | Elements after insertion point shift right                                                                                                                                                                                                                                                                                  |
| `AddSong (to end)`         | O(1)            | 0 ms    | 0 ms      | 1 ms       | 26 ms       | List adds to end and doesn't need to shift elements unless resizing occurs (amortized O(1))                                                                                                                                                                                                                                 |
| `RemoveSong (from start)`  | O(n)            | 0 ms    | 0 ms      | 25 ms      | 1,322 ms    | Search is O(n); And removing requires shifting elements left                                                                                                                                                                                                                                                                |
| `RemoveSong (from middle)` | O(n)            | 0 ms    | 8 ms      | 777 ms     | 74,738 ms   | Same as above — find then shift; But this time from the middle, so slightly less searching and shifting.                                                                                                                                                                                                                    |
| `RemoveSong (from end)`    | O(n)            | 0 ms    | 20 ms     | 1,457 ms   | 159,577 ms  | Even though technically, we know what the index is, the interface functions off of taking the song object you want to remove as the parameter, so we have to find it. But we don't have to shift much, if at all. Nevertheless, traversing through the whole thing to get to the one we want to remove takes a lot of time. |
| `PlayNext`                 | O(1)            | 0 ms    | 0 ms      | 0 ms       | 0 ms        | all we do is increment an integer by 1.                                                                                                                                                                                                                                                                                     |
| `MoveSongUp`               | O(n)            | 0 ms    | 28 ms     | 1,513 ms   | 237,842 ms  | Find by match with traversal (O(n)) then swap (O(1))                                                                                                                                                                                                                                                                        |
| `MoveSongDown`             | O(n)            | 0 ms    | 18 ms     | 1,676 ms   | 153,483 ms  | Same as above                                                                                                                                                                                                                                                                                                               |

*List<T> uses dynamic arrays under the hood with **amortized O(1)** for appending, unless resizing occurs.


## Implementation and performance of the playlist with a Linked List

### Implementation:
- I implemented the playlist using a **doubly linked list**, where each node contains a `Song` and links to the next and previous songs.
- The playlist tracks `_head`, `_tail`, `_currentSong`, and a count of songs.
- Adding, removing, or moving songs updates the node pointers directly without shifting other elements like in a list.
- `PlayNext` just follows the `.Next` pointer or wraps to `_head`.
- This structure provides **efficient insertion/removal at any position** without needing to shift all the other elements, which improves performance, especially for large playlists.
- But, it also has to traverse in order to lookup/search for elements, as opposed to a lists ability to access by index, and a dictionary's ability to lookup by hashing.

  ### LinkedListPlaylist Performance Summary
| Operation                | Time Complexity | 100 ops | 1,000 ops | 10,000 ops | 100,000 ops | Reason                                                       |
|--------------------------|-----------------|---------|-----------|------------|-------------|--------------------------------------------------------------|
| AddSong (to start)       | O(1)            | 0 ms    | 0 ms      | 1 ms       | 30 ms       | Uses `_head` pointer to add directly.                        |
| AddSong (to middle)      | O(n)            | 0 ms    | 1 ms      | 136 ms     | 13,886 ms   | Traverses list to find the insert position                   |
| AddSong (to end)         | O(1)            | 0 ms    | 0 ms      | 2 ms       | 46 ms       | Uses `_tail` pointer to insert directly at the end.          |
| RemoveSong (from start)  | O(1)            | 0 ms    | 0 ms      | 1 ms       | 15 ms       | Starts at the head when searching for song before unlinking. |
| RemoveSong (from middle) | O(n)            | 0 ms    | 11 ms     | 824 ms     | 81,468 ms   | Linear search + relink previous and next nodes.              |
| RemoveSong (from end)    | O(n)            | 0 ms    | 21 ms     | 1692 ms    | 171,083 ms  | No backward search; requires forward search (linear search). |
| PlayNext                 | O(1)            | 0 ms    | 0 ms      | 0 ms       | 1 ms        | Just advances pointer to `Next` node or wraps to `_head`.    |
| MoveSongUp               | O(n)            | 0 ms    | 34 ms     | 1684 ms    | 169,249     | Finds song and swaps pointers with `Prev`.                   |
| MoveSongDown             | O(n)            | 0 ms    | 18 ms     | 1739 ms    | 161,156     | Finds song and swaps pointers with `Next`.                   |


### Performance Comparison: Linked List vs List (Array-Based)

| Feature                                  | Linked List (`LinkedListPlaylist`)                                 | List (`ListPlaylist`)                                             |
|------------------------------------------|--------------------------------------------------------------------|-------------------------------------------------------------------|
| Add to end                               | O(1) – Fast due to `_tail` pointer                                 | O(1) amortized – Efficient with internal buffer                   |
| Add to start                             | O(1) – Efficient with `_head` pointer                              | O(n) – Requires shifting all elements                             |
| Add to middle                            | O(n) – Traverse to position                                        | O(n) – Shift elements to make space                               |
| Remove from start (by finding by match)  | O(1) – Start at head, then unlink                                  | O(n) – Requires shifting all others                               |
| Remove from middle (by finding by match) | O(n) – Linear search + unlink                                      | O(n) – Linear search + Shift after deletion                       |
| Remove from end (by finding by match)    | O(n) – Must traverse(linear search) to locate end                  | O(n) – Traverse(linear search) to find + Fast pop from back       |
| PlayNext                                 | O(1) – Just follow `.Next` or wrap to `_head`                      | O(1) – Just increment index with modulus operator                 |
| MoveSongUp / MoveSongDown                | O(n) – Traverse(linear search) to find and then swap node pointers | O(n) – Traverse(linear search) to find and then shift/swap values |


## Implementation and performance of the playlist with a Dictionary

### Implementation: 
- I wanted to use a dictionary to quickly be able to access a song by it's title, but also still be able to maintain the correct ordering of the songs in the playlist for the "playnext", "MoveSongUp", "MoveSongDown", and "ShowPlaylist" methods. 
- To be able to do this, I made 2 dictionaries. 
- indexToSong, for mapping an index to a song object (to keep the order)
- titleToIndex, for mapping song titles to their index, for quick lookup. 
- that way, whenever I need to look for a song I want to perform an operation on, I can just pass its title in, and get its index, then insert its index and get its song object. 
- This way, I could have the "currentIndex" for the Playnext method work similarly to what I did in the List Playlist, basing it off of index logic. 
- This made it so that I could easily carry out MoveSongUp/Down really fast, 
- But whenever I wanted to Remove a song, I would need to linearly "shift" the keys and values that came after the song I removed to remove gaps in the "indexes", similar to how a list needs to do the same thing. 

  ### DictionaryPlaylist Performance Summary
| Operation                | Time Complexity | 100 ops | 1,000 ops | 10,000 ops | 100,000 ops | Reason                                                                                                                                                                                                                                                                                                                                                      |
|--------------------------|-----------------|---------|-----------|------------|-------------|-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| AddSong (to end)         | O(1)            | 0 ms    | 0 ms      | 2 ms       | 48 ms       | Insertions in dictionaries are O(1), and I don't have to worry about "shifting things over" in order to maintain order without gaps if I am appending at the end                                                                                                                                                                                            |
| RemoveSong (from start)  | O(n)            | 0 ms    | 28 ms     | 2,019 ms   | 213,237 ms  | Finding and removing the song can be done in O(1) time, but in order to keep the songs in the order I want them in, without gaps, I need to linearly shift everything that comes after the "index" I removed at. Compared to something like a linked list, this is very slow for removing from the start. Compared to a list, it isn't too different.       |
| RemoveSong (from middle) | O(n)            | 0 ms    | 8 ms      | 879 ms     | 102,658 ms  | Same as above, except, this time, it is removing from the middle, so we don't have to shift quite as much. Since a linked list has to traverse to the position you want to remove at, while we can just access it in O(1) time, things balance out, and it is on par with a linked lists's performance. Compared to a list, this isn't too different either. |
| RemoveSong (from end)    | O(1)            | 0 ms    | 0 ms      | 1 ms       | 17 ms       | I don't need to shift anything over if I am removing from the end, which means this can be done really fast. This is faster than removing from the end in a list implementation, and also far better than doing this with the linked list implementation                                                                                                    |
| PlayNext                 | O(1)            | 0 ms    | 0 ms      | 0 ms       | 1 ms        | It just increments the pointer                                                                                                                                                                                                                                                                                                                              |
| MoveSongUp               | O(1)            | 0 ms    | 0 ms      | 2 ms       | 50 ms       | Since we can find things easily in a set, moveup and movedown are really fast since other than that, all you are doing is swapping values. Compared to other structures, this is much better.                                                                                                                                                               |
| MoveSongDown             | O(1)            | 0 ms    | 0 ms      | 2 ms       | 32 ms       | same as above                                                                                                                                                                                                                                                                                                                                               |

- note: adding to the start would take O(n) since we have to shift the indexes, similar to a list. A linked list does this faster.
- node: adding to the middle would also take O(n) time in a similar way, but it would still be able to compete pretty well with a linked list because of how a linked list has to traverse to the part you want to add to.

## Information that will influence my Recommendations:

### Performance Comparison
| **Operation**             | **ListPlaylist** (`List`) | **LinkedListPlaylist** (`LinkedList`)                                                                                                                                     | **DictionaryPlaylist** (`Two Dictionaries`) |
|---------------------------|---------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------|---------------------------------------------|
| AddSong (to start)        | O(n)                      | O(1)                                                                                                                                                                      | O(n)                                        |
| AddSong (to middle)       | O(n)                      | O(n)                                                                                                                                                                      | O(n)                                        |
| AddSong (to end)          | O(1)                      | O(1)                                                                                                                                                                      | O(1)                                        |
| RemoveSong (from start)   | O(n)                      | O(1)                                                                                                                                                                      | O(n)                                        |
| RemoveSong (middle)       | O(n)                      | O(n)                                                                                                                                                                      | O(n)                                        |
| RemoveSong (from end)     | O(n)                      | O(n): if we just wanted to remove from the end without caring about what song was there, it would be O(1), but since we are removing by lookup, that lookup takes a while | O(1)                                        |
| MoveSongUp / MoveSongDown | O(n)                      | O(n)                                                                                                                                                                      | O(1)                                        |
| PlayNext                  | O(1)                      | O(1)                                                                                                                                                                      | O(1)                                        |
| Memory Usage              | Low                       | Medium (extra pointers)                                                                                                                                                   | High (multiple maps)                        |




### Trade-Offs Observed

#### **ListPlaylist (List)**
- **Pros**: Easiest to implement and debug. Great for index based access. Low amount of memory needed.
- **Cons**: Slow for inserts/removals in the start or middle due to shifting elements. Can also be hard to access things by match/lookup, and only can lookup/search things well if you know what their index is. 

#### **LinkedListPlaylist (LinkedList)**
- **Pros**: Efficient for frequent insertions at start, and end, and for frequent removals at the start.
- **Cons**: Poor for random access or searching. Complicated pointer logic when moving or locating songs. Requires a bit more memory than a list

#### **DictionaryPlaylist (Two Dictionaries)**
- **Pros**: Fast lookup by match. Scales well for search-heavy tasks. Adds and removes from the end really well. 
- **Cons**: Higher memory usage. Reindexing slows down removal operations in a way similar to the list. More complicated logic to maintain order.





### Frequency of Playlist Operations

Understanding how people actually use playlists helps us prioritize performance for the most common operations. Here’s a ranked breakdown of which actions happen the most, why, when they usually happen — and how each data structure handles it in terms of performance.



#### 1. Play Next
- **Frequency:** Most frequent
- **Why:** Happens continuously during playback, either automatically or when the user taps “next.”
- **Example:** User listens to a playlist while working or driving — every song transition triggers this.
- **Performance (Best to Worst):**
  - **DictionaryPlaylist:** `O(1)` – instant access via current index
  - **ListPlaylist:** `O(1)` – uses a simple index
  - **LinkedListPlaylist:** `O(1)` – uses a pointer to current node



#### 2. Add Song to the End
- **Frequency:** Very frequent
- **Why:** Most users build playlists by adding songs to the end — this is the default in most apps.
- **Example:** User hears a good song and hits “Add to Playlist” — it gets put at the end.
- **Performance (Best to Worst):**
  - **DictionaryPlaylist:** `O(1)` – appends at next index and maps title
  - **ListPlaylist:** `O(1)` – list appends are efficient
  - **LinkedListPlaylist:** `O(1)` – just appends at tail



#### 3. Remove Song from the End
- **Frequency:** Happens often
- **Why:** Users frequently undo recent adds. For example, they'll add a song by accident, or just change their mind about whether they want to add it or not, and then want to removing it.
- **Example:** User adds a song but immediately regrets it and removes it.
- **Performance (Best to Worst):**
  - **DictionaryPlaylist:** `O(1)` – can the song you want to remove in O(1) time, and can then remove it without having to shift other "indexes"
  - **ListPlaylist:** `O(n), but could be O(1) with a differnt type of interface` – has to 'traverse' to the song you want to remove with this kind of interface. But in a different kind of interface, where we can input the index we want to remove at, we could just access by index and then remove.
  - **LinkedListPlaylist:** `O(n)` – must traverse to node before the last one
  



#### 4. Remove Song from the Middle or Start
- **Frequency:** Moderately frequent
- **Why:** Happens during occasional cleanups or when users want to get rid of older songs.
- **Example:** User scrolls up to remove a song they’re tired of or realized they didn't like after having it in that playlist for some time.
- **Performance (Best to Worst):**
  - **LinkedListPlaylist:** `O(1) for removing from start, O(n) for removing from the middle` (once at node) – pointer swap. for the start, it doesn't have to traverse to get there, but for the middle, it does
  - **DictionaryPlaylist:** `O(n)` – can access the song you want to remove really fast, but re-indexing is required in both dictionaries
  - **ListPlaylist:** `O(n)` – with this interface, has to access by iteration, and then shift all items after
  



#### 5. Move Songs Up or Down
- **Frequency:** Less frequent
- **Why:** Some users reorder because they prefer a certain order, but most don’t manage playlists this closely day to day.
- **Example:** User wants the highest-energy song to play earlier or later on in their workout playlist.
- **Performance (Best to Worst):**
  - **DictionaryPlaylist:** `O(1)` – can access the song you want to move in O(1) time
  - **ListPlaylist:** `O(n), but could be O(1) if we allowed accessing by index in the interface` - has to iterate through until it reaches the song you want to move. But if you were to change the interface to allow accessing songs by index, you could access it in O(1) time.
  - **LinkedListPlaylist:** `O(n)`- has to traverse to the song you want to move.
  



#### 6. Add Song to the Start or Middle
- **Frequency:** Rare
- **Why:** Most users don’t bother inserting songs anywhere but the end. It's more effort for not much gain.
- **Example:** User manually places a new intro song at the top — but this is pretty uncommon.
- **Performance (Best to Worst):**
  - **LinkedListPlaylist:** `O(1) for start, and O(n) for middle` – efficient insert at head for the start, but for the middle, has to traverse to the place you want to add the song to.
  - **DictionaryPlaylist:** `O(n)` – shifts indexes and updates both dictionaries
  - **ListPlaylist:** `O(n)` – shifts elements to make space


#  Final Recommendations
## Recommendations given that I can't change the interface: 

### **First Recommendation: `DictionaryPlaylist` if Performance is Critical**

If performance was the most important factor — like if this playlist system needed to scale up and handle huge playlists with many users performing many operaitons at the same time, or if it needed to run on performance-constrained devices — I’d go with the `DictionaryPlaylist` implementation. It performs the best on almost all the most frequently used operations and still holds up well on most of the others too.

#### Justification
- **Performance Focused**: It’s `O(1)` for `PlayNext`, `Add to End` and `Remove from End` and even `Move Up/Down`. It is also on par with the other data structures when it comes to adding to and removing from the middle.
- **Scalable**: Can handle large playlists with minimal slowdown in the most important areas.
- **Trade-Off**: Slightly more memory use and code complexity due to maintaining two dictionaries (`titleToIndex` and `indexToSong`), but the speed gains often justify it if you're working at scale or building something that needs to feel extremely responsive.

### **Alternate Recommendation: `ListPlaylist` if Simplicity and or Memory Efficiency is Critical**

If I wanted to go for something that uses less memory and is easy to read and implement, I would choose a list for the playlist feature.
I would probably want to change the interface slightly to allow lookup by index, but even if I wasn't allowed to do that, its performance still comes close to the dictionary in the majority of the most frequently used operations.


### Justification
- **Simplicity**: Easiest to maintain and debug. Clean logic with minimal edge cases. And if I were to need to add new features or functionalities like a shuffle feature, the list works well with that too, especially if we can use the random access abilities of accessing by index.
- **Realistic Usage**: Most users listen to playlists in order, add to the end, or occasionally remove a song(from the end)— all operations that a List can do in O(1) time.
- **Performance**: Fast for the most common operations (play next, add to end, remove last).
- **Memory Efficiency**: No mappings or pointer objects.
- **UI Alignment**: Matches how playlists are rendered and manipulated in most app interfaces.




## Recommendation given that I can change the interface: 

### **Recommendation: `LinkedListPlaylist`**

If I were allowed to slightly modify the interface and add a `RemoveLast()` method — one that removes the last song in the playlist **without** requiring the user to specify the song, then the `LinkedListPlaylist` implementation could be significantly improved.

This would allow removal from the end in `O(1)` time, instead of `O(n)`, since we'd no longer need to traverse the list to find the node we want to remove at.

#### With that change, `LinkedListPlaylist` would support:
- **Play Next:** `O(1)`
- **Add Song to End:** `O(1)`
- **Remove Last Song:** `O(1)` *(with `RemoveLast()` method)*
- **Remove First Song:** `O(1)` *(this is something neither the Dictionary nor List implementation can do in constant time)*
- **Remove from Middle:** `O(n)` — same as the other implementations
- **Move Up / Move Down:** `O(n)` — not as fast as Dictionary, but these aren’t high-frequency operations

#### Why This Matters
This would make `LinkedListPlaylist` perform **just as well or better** than the others on all of the most common operations:
- Most-used operations like `PlayNext`, `Add to End`, and `Remove from End` would all be `O(1)`
- It would also uniquely support `Remove from Start` in `O(1)` time, giving it a small but useful advantage

While move operations (`MoveSongUp`, `MoveSongDown`) would still be slower (`O(n)`), those aren’t performed frequently enough to outweigh the benefits.

This small change to the interface would let the linked list structure truly shine — especially in a music app where efficient additions/removals at either end of the playlist are common and valuable.



