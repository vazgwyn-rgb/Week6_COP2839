using Microsoft.AspNetCore.Mvc;
using Bookstore.Models;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace Bookstore.Controllers
{
    public class BookController : Controller
    {
        private Repository<Book> data { get; set; }
        private IWebHostEnvironment env { get; set; }
        private IConfiguration config { get; set; }

        public BookController(BookstoreContext ctx, IWebHostEnvironment env, IConfiguration config)
        {
            data = new Repository<Book>(ctx);
            this.env = env;
            this.config = config;
        }


        public RedirectToActionResult Index() => RedirectToAction("List");

        public ViewResult List(BookGridData values)
        {
            // create options for querying books
            var options = new QueryOptions<Book>
            {
                Includes = "Authors, Genre",
                OrderByDirection = values.SortDirection,
                PageNumber = values.PageNumber,
                PageSize = values.PageSize
            };
            if (values.IsSortByGenre)
                options.OrderBy = b => b.GenreId;
            else if (values.IsSortByPrice)
                options.OrderBy = b => b.Price;
            else
                options.OrderBy = b => b.Title;

            // create view model
            var vm = new BookListViewModel
            {
                Books = data.List(options),
                CurrentRoute = values,
                TotalPages = values.GetTotalPages(data.Count)
            };

            return View(vm);
        }

        public ViewResult Details(int id)
        {
            var book = data.Get(new QueryOptions<Book>
            {
                Where = b => b.BookId == id,
                Includes = "Authors, Genre"
            }) ?? new Book();
            return View(book);
        }
        [HttpPost]
        public RedirectToActionResult PageSize(int pagesize, BookGridData values)
        {
            values.PageSize = pagesize;
            values.PageNumber = 1;

            return RedirectToAction("List", values);
        }

        public RedirectToActionResult ExportToXml()
        {
            var options = new QueryOptions<Book> { Includes = "Authors, Genre" };
            var books = data.List(options).ToList();

            var doc = new XDocument(
                new XElement("Books",
                books.Select(b =>
                new XElement("Book",
                new XElement("Id", b.BookId),
                new XElement("Title", b.Title),
                new XElement("Price", b.Price),
                new XElement("Genre", b.Genre != null ? b.Genre.Name : ""),
                new XElement("Authors",
                (b.Authors ?? new List<Author>()).Select(a =>
                new XElement("Author", a.FullName)
               )
            )
         )
      )
   )
);
            string relativePath = config["XmlExport:BooksPath"] ?? "data/books.xml";
            string filePath = Path.Combine(env.WebRootPath, relativePath);

            string? folder = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(folder) && !Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            doc.Save(filePath);

            TempData["Message"] = $"Exported {books.Count} books to /{relativePath}.";
            return RedirectToAction("List");
        }

    }
}
