using System;
using System.Collections.Generic;

namespace PRELIM_A2_BSIT_31A2_JoseGabriel_Ricacho.Models
{
    public class BorrowedBook
    {
        public Book Book { get; set; }
        public DateTime DateBorrowed { get; set; }
        public DateTime DateToBeReturned { get; set; }
        public DateTime? DateReturned { get; set; }
    }

    public class User
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        public List<BorrowedBook> BorrowedBooks { get; set; } = new List<BorrowedBook>();
    }
}
