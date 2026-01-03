using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Album : IPrimary
    {
        public Guid Id { get; }
        public string Name { get; set; }
        public int Genre { get; set; }
        public String Artist { get; set; }
        public int Cost { get; set; }

        public Album(string name, int genre, string artist, int cost)
        {
            Id = Guid.NewGuid();
            Name = name;
            Genre = genre;
            Artist = artist;
            Cost = cost;
        }
    }
}
