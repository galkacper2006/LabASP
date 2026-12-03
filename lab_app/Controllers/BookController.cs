
using System.Text;
using System.Linq;
using lab_app.Models;
using Microsoft.AspNetCore.Mvc;
using lab_app.Filters;
using lab_app.Services;

namespace lab_app.Controllers;

[ServiceFilter(typeof(LogActionFilter), Order = 1)]
[ServiceFilter(typeof(MeasureTimeFilter), Order = 2)]
public class BookController : Controller
{
    private readonly IBookService _books;

    public BookController(IBookService books)
    {
        _books = books;
    }

    // LAB 4 - Lista książek, wyszukiwanie i stronicowanie
    public async Task<IActionResult> Index(
        int page = 1,
        int pageSize = 5,
        string? search = null,
        string sort = "title",
        string dir = "asc")
    {
        pageSize = Math.Clamp(pageSize, 1, 100);

        var result = await _books.GetPageAsync(
            page, pageSize, search, sort, dir);

        ViewBag.Search = search ?? "";
        ViewBag.Sort = sort;
        ViewBag.Dir = dir;
        ViewBag.PageSize = pageSize;

        return View(result);
    }

    // LAB 4 - Dodawanie książki GET
    [HttpGet]
    public IActionResult Create()
    {
        return View(new BookFormViewModel());
    }

    // LAB 4 - Dodawanie książki POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookFormViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        if (await _books.IsbnExistsAsync(vm.Isbn))
        {
            ModelState.AddModelError(
                nameof(vm.Isbn),
                "Książka o takim ISBN już istnieje.");

            return View(vm);
        }

        await _books.AddAsync(ToBook(vm));

        TempData["Success"] =
            $"Dodano książkę „{vm.Title}”.";

        return RedirectToAction(nameof(Index));
    }

    // LAB 4 - Szczegóły książki
    // Zachowany routing atrybutowy z Lab 3
    [HttpGet("Book/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var book = await _books.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        ViewBag.Id = id;

        return View(book);
    }

    // LAB 4 - Edycja GET
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _books.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        return View(ToForm(book));
    }

    // LAB 4 - Edycja POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, BookFormViewModel vm)
    {
        if (id != vm.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(vm);

        if (await _books.IsbnExistsAsync(vm.Isbn, id))
        {
            ModelState.AddModelError(
                nameof(vm.Isbn),
                "Książka o takim ISBN już istnieje.");

            return View(vm);
        }

        var updated = await _books.UpdateAsync(ToBook(vm));

        if (!updated)
            return NotFound();

        TempData["Success"] =
            $"Zaktualizowano książkę „{vm.Title}”.";

        return RedirectToAction(nameof(Index));
    }

    // LAB 4 - Usuwanie GET
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _books.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        return View(book);
    }

    // LAB 4 - Usuwanie POST
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var deleted = await _books.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        TempData["Success"] = "Usunięto książkę.";

        return RedirectToAction(nameof(Index));
    }

    // LAB 1 - Hello
    public IActionResult Hello() =>
        Content(
            "Witaj w BookStore!",
            "text/plain; charset=utf-8");

    // LAB 1 - Status
    public IActionResult Status(int code = 200) =>
        StatusCode(code);

    // LAB 1 - Echo
    public IActionResult Echo(
        [FromQuery] string name = "nieznajomy",
        [FromQuery] int count = 1) =>
        Content(string.Join("\n",
            Enumerable.Repeat(
                $"Cześć, {name}!",
                Math.Clamp(count, 1, 20))));

    // LAB 1 - Square
    public IActionResult Square(int id) =>
        Content($"{id}^2 = {id * id}");

    // LAB 1 - Import
    [HttpPost]
    public IActionResult Import([FromBody] BookDto dto) =>
        Json(new
        {
            received = dto.Title,
            dto.Isbn,
            dto.Price
        });

    // LAB 1 - Inspect
    public IActionResult Inspect()
    {
        var sb = new StringBuilder();

        sb.AppendLine($"Method: {Request.Method}");
        sb.AppendLine(
            $"Path: {Request.Path}{Request.QueryString}");

        foreach (var h in Request.Headers)
        {
            sb.AppendLine($"{h.Key}: {h.Value}");
        }

        return Content(
            sb.ToString(),
            "text/plain; charset=utf-8");
    }

    // LAB 1 - Sum
    public IActionResult Sum(
        [FromQuery] int a,
        [FromQuery] int b)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(
                "Parametry a i b muszą być liczbami całkowitymi.");
        }

        return Content((a + b).ToString());
    }

    // LAB 1 - UserAgent
    public IActionResult UserAgent() =>
        Content(
            Request.Headers.UserAgent.ToString(),
            "text/plain; charset=utf-8");

    // LAB 1 - Health
    public IActionResult Health() =>
        Json(new
        {
            status = "ok",
            time = DateTime.Now
        });

    // LAB 3 - Książki według roku
    // LAB 4 - Dane pobierane z SQLite
    public async Task<IActionResult> ByYear(int year)
    {
        var books = await _books.GetByYearAsync(year);

        ViewBag.Heading = $"Książki z roku {year}";

        return View("Filtered", books);
    }

    // LAB 3 - Książka według ISBN
    // LAB 4 - Dane pobierane z SQLite
    public async Task<IActionResult> ByIsbn(string isbn)
    {
        var book = await _books.GetByIsbnAsync(isbn);

        if (book == null)
            return NotFound();

        return RedirectToAction(
            nameof(Details),
            new { id = book.Id });
    }

    // LAB 3 - Test błędu 500
    public IActionResult Boom()
    {
        throw new InvalidOperationException(
            "Celowy wyjątek");
    }

    // LAB 3 - Archiwum
    // LAB 4 - Dane pobierane z SQLite
    public async Task<IActionResult> Archive(
        int year, int month)
    {
        var books = await _books.GetArchiveAsync(
            year, month);

        ViewBag.Heading =
            $"Książki z {month:D2}/{year}";

        return View("Filtered", books);
    }

    // LAB 4 - Mapowanie Book na BookFormViewModel
    private static BookFormViewModel ToForm(Book book)
    {
        return new BookFormViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Isbn = book.Isbn,
            PublicationDate = book.PublicationDate,
            NumPages = book.NumPages,
            Price = book.Price,
            Author = book.Author,
            Publisher = book.Publisher
        };
    }

    // LAB 4 - Mapowanie BookFormViewModel na Book
    private static Book ToBook(BookFormViewModel vm)
    {
        return new Book
        {
            Id = vm.Id,
            Title = vm.Title,
            Isbn = vm.Isbn,
            PublicationDate = vm.PublicationDate,
            NumPages = vm.NumPages,
            Price = vm.Price,
            Author = vm.Author,
            Publisher = vm.Publisher
        };
    }
}
