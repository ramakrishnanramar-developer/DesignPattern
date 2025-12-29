using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Behavioural
{
    public class Song
    {
        public string Title { get; set; }
    }

    public class Playlist : IEnumerable<Song>
    {
        private List<Song> songs = new();
        public void Add(Song song) => songs.Add(song);

        public IEnumerator<Song> GetEnumerator() => songs.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

}
