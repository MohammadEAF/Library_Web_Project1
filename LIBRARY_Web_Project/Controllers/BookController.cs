using LIBRARY_Web_Project.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LIBRARY_Web_Project.Controllers
{
    public class BookController : Controller
    {
        private readonly LibraryContextDb _context;

        public BookController(LibraryContextDb context)
        {
            _context = context;
        }

        
        public IActionResult BookList()
        {
            var books = _context.Books
                .Where(b => !_context.Borrows.Any(br => br.BookId == b.Id && !br.IsReturned))
                .ToList();

            return View(books);
        }

        
        public IActionResult SearchByTitle(string title)
        {
            var borrowedBookIds = _context.Borrows
                .Where(b => !b.IsReturned)
                .Select(b => b.BookId);

            var books = _context.Books
                .Where(b => b.Title.Contains(title) &&
                            !borrowedBookIds.Contains(b.Id))
                .ToList();

            return View("BookList", books);
        }

        
        public IActionResult SearchByAuthor(string author)
        {
            var borrowedBookIds = _context.Borrows
                .Where(b => !b.IsReturned)
                .Select(b => b.BookId);

            var books = _context.Books
                .Where(b => b.Author.Contains(author) &&
                            !borrowedBookIds.Contains(b.Id))
                .ToList();

            return View("BookList", books);
        }
    }
}