Playlist feature backend.                                              June 2023
Rexburg, ID

Data Structures and Algorithms
- Implemented the playlist engine in C#/.NET 8 three ways (List, custom doubly linked list, dictionary-backed hybrid) and shipped four runnable console apps exposing AddSong, RemoveSong, PlayNext, MoveSongUp, MoveSongDown, and ShowPlaylist.
- Authored 64 NUnit unit tests plus performance harnesses that drove 100/1k/10k/100k-operation workloads, capturing 96 timing data points across the three implementations.
- Quantified trade-offs: linked-list head inserts complete in 1 ms for 10k songs (~92% faster than the List version's 13 ms), dictionary removals from the front cost 2,019 ms because of reindexing, while PlayNext stays under 1 ms even through 100k iterations.
- Produced a recommendation report selecting the dictionary-backed approach for raw throughput, the list implementation for maintainability, and a hash-augmented linked list (with RemoveLast) as the ideal hybrid for production playlists.
