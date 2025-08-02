using Microsoft.AspNetCore.Mvc;
using PRELIM_A2_BSIT_31A2_JoseGabriel_Ricacho.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PRELIM_A2_BSIT_31A2_JoseGabriel_Ricacho.Controllers
{
    public class LibraryController : Controller
    {
        // Simulated storage
        public static List<Author> Authors = new();
        public static List<Book> Books = new();
        public static List<User> Users = new();

        // Index view
        public IActionResult Index()
        {
            if (!Books.Any())
                SeedData();

            ViewBag.Books = Books;
            ViewBag.Users = Users;
            return View();
        }

        // Adds a new book to the collection
        [HttpPost]
        public IActionResult AddBook(string isbn, string title, string genre, DateTime publishedDate, int authorId)
        {
            var author = Authors.FirstOrDefault(a => a.AuthorID == authorId);
            if (author == null)
                return BadRequest("Author not found");

            Books.Add(new Book
            {
                ISBN = isbn,
                Title = title,
                Genre = genre,
                DatePublished = publishedDate,
                Author = author
            });

            return RedirectToAction("Index");
        }

        // User borrows a book
        [HttpPost]
        public IActionResult BorrowBook(int userId, string isbn, DateTime returnBy)
        {
            var user = Users.FirstOrDefault(u => u.UserID == userId);
            var book = Books.FirstOrDefault(b => b.ISBN == isbn);

            if (user == null || book == null)
                return BadRequest("User or book not found");

            var borrowedBook = new BorrowedBook
            {
                Book = book,
                DateBorrowed = DateTime.Now,
                DateToBeReturned = returnBy
            };

            user.BorrowedBooks.Add(borrowedBook);
            return RedirectToAction("Index");
        }

        // User returns a book
        [HttpPost]
        public IActionResult ReturnBook(int userId, string isbn)
        {
            var user = Users.FirstOrDefault(u => u.UserID == userId);
            if (user == null)
                return BadRequest("User not found");

            var borrowed = user.BorrowedBooks.FirstOrDefault(b => b.Book.ISBN == isbn && b.DateReturned == null);
            if (borrowed == null)
                return BadRequest("Book not found or already returned");

            borrowed.DateReturned = DateTime.Now;
            return RedirectToAction("Index");
        }

        // Seed demo data
        private void SeedData()
        {
            Authors = new List<Author>
    {
        new Author { AuthorID = 1, Name = "J.K. Rowling", Biography = "British author, best known for the Harry Potter series." },
        new Author { AuthorID = 2, Name = "George Orwell", Biography = "English novelist and essayist, famous for 1984 and Animal Farm." },
        new Author { AuthorID = 3, Name = "J.R.R. Tolkien", Biography = "English writer and scholar, author of The Lord of the Rings." },
        new Author { AuthorID = 4, Name = "Jane Austen", Biography = "English novelist known for works like Pride and Prejudice." },
        new Author { AuthorID = 5, Name = "Mark Twain", Biography = "American author of Huckleberry Finn and Tom Sawyer." },
        new Author { AuthorID = 6, Name = "F. Scott Fitzgerald", Biography = "Author of The Great Gatsby, exploring the Jazz Age." },
        new Author { AuthorID = 7, Name = "Ernest Hemingway", Biography = "American author and journalist, known for concise prose." },
        new Author { AuthorID = 8, Name = "Agatha Christie", Biography = "Queen of mystery novels, creator of Poirot and Marple." },
        new Author { AuthorID = 9, Name = "Leo Tolstoy", Biography = "Russian novelist, famous for War and Peace and Anna Karenina." },
        new Author { AuthorID = 10, Name = "Harper Lee", Biography = "Author of To Kill a Mockingbird." }
    };

            Books = new List<Book>
    {
        new Book { ISBN = "B001", Title = "Harry Potter and the Philosopher's Stone", Genre = "Fantasy", DatePublished = new DateTime(1997, 6, 26), Author = Authors[0] },
        new Book { ISBN = "B002", Title = "1984", Genre = "Dystopian", DatePublished = new DateTime(1949, 6, 8), Author = Authors[1] },
        new Book { ISBN = "B003", Title = "The Hobbit", Genre = "Fantasy", DatePublished = new DateTime(1937, 9, 21), Author = Authors[2] },
        new Book { ISBN = "B004", Title = "Pride and Prejudice", Genre = "Romance", DatePublished = new DateTime(1813, 1, 28), Author = Authors[3] },
        new Book { ISBN = "B005", Title = "Adventures of Huckleberry Finn", Genre = "Adventure", DatePublished = new DateTime(1884, 12, 10), Author = Authors[4] },
        new Book { ISBN = "B006", Title = "The Great Gatsby", Genre = "Classic", DatePublished = new DateTime(1925, 4, 10), Author = Authors[5] },
        new Book { ISBN = "B007", Title = "The Old Man and the Sea", Genre = "Literary Fiction", DatePublished = new DateTime(1952, 9, 1), Author = Authors[6] },
        new Book { ISBN = "B008", Title = "Murder on the Orient Express", Genre = "Mystery", DatePublished = new DateTime(1934, 1, 1), Author = Authors[7] },
        new Book { ISBN = "B009", Title = "War and Peace", Genre = "Historical", DatePublished = new DateTime(1869, 1, 1), Author = Authors[8] },
        new Book { ISBN = "B010", Title = "To Kill a Mockingbird", Genre = "Classic", DatePublished = new DateTime(1960, 7, 11), Author = Authors[9] }
    };

            Users = new List<User>
    {
        new User { UserID = 1, Username = "Ronan Ga", Email = "RonanGa@gmail.com", ContactNumber = "09171234567" },
        new User { UserID = 2, Username = "Gab Ricacho", Email = "JGRicacho@gmail.com", ContactNumber = "09281234567" },
        new User { UserID = 3, Username = "Alex Hoybia", Email = "AlexHoybia@gmail.com", ContactNumber = "09181231234" },
        new User { UserID = 4, Username = "Jonrich Canilao", Email = "JayArCanilao@gmail.com", ContactNumber = "09998887766" },
        new User { UserID = 5, Username = "Jmark Garcia", Email = "JmarkGarcia@gmail.com", ContactNumber = "09179990001" },
        new User { UserID = 6, Username = "Matt Gonzales", Email = "TTamGon@gmail.com", ContactNumber = "09051112233" },
        new User { UserID = 7, Username = "Archie Pena", Email = "ArchiePena@gmail.com", ContactNumber = "09334445566" },
        new User { UserID = 8, Username = "Ulrich Atienza", Email = "Owlrich@gmail.com", ContactNumber = "09440011223" },
        new User { UserID = 9, Username = "Raymond Pedrina", Email = "Rayray@gmail.com", ContactNumber = "09663335544" },
        new User { UserID = 10, Username = "Kurt Briones", Email = "Kurtzy@gmail.com", ContactNumber = "09552221100" }
    };
        }

    }
}
