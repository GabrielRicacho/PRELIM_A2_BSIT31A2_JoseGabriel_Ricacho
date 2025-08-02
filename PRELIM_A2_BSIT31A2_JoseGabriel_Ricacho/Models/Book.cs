using System;

namespace PRELIM_A2_BSIT_31A2_JoseGabriel_Ricacho.Models
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public DateTime DatePublished { get; set; }
        public Author Author { get; set; }
    }
}
