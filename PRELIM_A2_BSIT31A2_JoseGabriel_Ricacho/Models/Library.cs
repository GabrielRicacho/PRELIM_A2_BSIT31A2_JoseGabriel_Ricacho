using System.Collections.Generic;

namespace PRELIM_A2_BSIT_31A2_JoseGabriel_Ricacho.Models
{
    public class Library
    {
        public string Location { get; set; }
        public List<Book> ListOfBooks { get; set; } = new List<Book>();
    }
}
