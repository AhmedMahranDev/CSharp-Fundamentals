namespace DataStructures;

// ============================================================
// TOPIC: LinkedList
//
// A LinkedList<T> stores items as a chain of "nodes", where each
// node points to the next one (and the previous one, since C#'s
// version is doubly-linked). Unlike an array or List<T>, adding
// or removing items in the middle doesn't require shifting
// everything else around.
//
// Real-world example: A song playlist you can insert songs into
// ============================================================
public static class LinkedListExample
{
    public static void Run()
    {
        LinkedList<string> playlist = new LinkedList<string>();

        // AddLast: add to the end of the list
        playlist.AddLast("Intro Track");
        playlist.AddLast("Main Song");
        playlist.AddLast("Outro Track");

        Console.WriteLine("Playlist:");
        PrintPlaylist(playlist);

        // AddFirst: add to the beginning of the list
        playlist.AddFirst("Opening Jingle");

        // Finding a node so I can insert relative to it
        LinkedListNode<string>? mainSongNode = playlist.Find("Main Song");
        if (mainSongNode != null)
        {
            // Inserting a new song right before "Main Song"
            playlist.AddBefore(mainSongNode, "Warm-up Track");
        }

        Console.WriteLine("\nUpdated playlist:");
        PrintPlaylist(playlist);

        // Removing an item
        playlist.Remove("Intro Track");

        Console.WriteLine("\nPlaylist after removing 'Intro Track':");
        PrintPlaylist(playlist);
    }

    private static void PrintPlaylist(LinkedList<string> playlist)
    {
        int trackNumber = 1;
        foreach (string song in playlist)
        {
            Console.WriteLine($"  {trackNumber}. {song}");
            trackNumber++;
        }
    }
}
