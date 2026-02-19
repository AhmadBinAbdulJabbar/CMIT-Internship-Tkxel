using FirstAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        static private List<Book> books = new List<Book>
        {
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", YearPublished = 1925 },
            new Book { Id = 2, Title = "1984", Author = "George Orwell", YearPublished = 1949 },
            new Book { Id = 3, Title = "Project Hail Mary", Author = "Andy Weir", YearPublished = 2021 },
            new Book { Id = 4, Title = "The Hobbit", Author = "J.R.R. Tolkien", YearPublished = 1937 },
            new Book { Id = 5, Title = "Atomic Habits", Author = "James Clear", YearPublished = 2018 },
            new Book { Id = 6, Title = "The Catcher in the Rye", Author = "J.D. Salinger", YearPublished = 1951 },
            new Book { Id = 7, Title = "Dune", Author = "Frank Herbert", YearPublished = 1965 },
            new Book { Id = 8, Title = "Circe", Author = "Madeline Miller", YearPublished = 2018 },
            new Book { Id = 9, Title = "The 7 Habits of Highly Effective People", Author = "Stephen Covey", YearPublished = 1989 },
            new Book { Id = 10, Title = "Tomorrow, and Tomorrow, and Tomorrow", Author = "Gabrielle Zevin", YearPublished = 2022 }
        };


        [HttpGet]
        public ActionResult<List<Book>> GetBooks()
        {
            return Ok(books);
        }


        [HttpGet("{id}")]
        public ActionResult<Book> GetBookById(int id)
        {
            //var book = books[id];
            var book = books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return NotFound();
            
            return Ok(book);
        }
    }
}
