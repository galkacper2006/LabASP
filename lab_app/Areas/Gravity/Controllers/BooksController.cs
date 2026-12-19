
using System;
using System.Linq;
using System.Threading.Tasks;
using lab_app.Gravity.Data;
using lab_app.Gravity.Models;
using lab_app.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace lab_app.Areas.Gravity.Controllers;

[Area("Gravity")]
public class BooksController : Controller
{
    private readonly GravityContext _context;

    public BooksController(GravityContext context)
    {
        _context = context;
    }


    public async Task<IActionResult> Index(int page = 1, string? search = null)
    {
        const int pageSize = 20;

        IQueryable<Book> q = _context.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";

            q = q.Where(b =>
                EF.Functions.Like(b.Title!, pattern) ||
                b.Authors.Any(a =>
                    EF.Functions.Like(a.AuthorName!, pattern)));
        }

        int total = await q.CountAsync();

        page = Math.Clamp(
            page,
            1,
            Math.Max(1, (int)Math.Ceiling(total / (double)pageSize)));

        var items = await q
            .Include(b => b.Language)
            .Include(b => b.Publisher)
            .Include(b => b.Authors)
            .OrderBy(b => b.Title)
            .ThenBy(b => b.BookId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .AsSplitQuery()
            .ToListAsync();

        ViewBag.Search = search;

        return View(new PagedResult<Book>(
            items, page, pageSize, total));
    }


    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var book = await _context.Books
            .AsNoTrackingWithIdentityResolution()
            .Include(b => b.Language)
            .Include(b => b.Publisher)
            .Include(b => b.Authors)
                .ThenInclude(a => a.Books)
            .AsSplitQuery()
            .FirstOrDefaultAsync(b => b.BookId == id);

        if (book == null)
            return NotFound();

        return View(book);
    }


    private async Task LoadSelectLists(Book? book = null)
    {
        ViewData["LanguageId"] = new SelectList(
            await _context.BookLanguages
                .AsNoTracking()
                .OrderBy(x => x.LanguageName)
                .ToListAsync(),
            "LanguageId",
            "LanguageName",
            book?.LanguageId);

        ViewData["PublisherId"] = new SelectList(
            await _context.Publishers
                .AsNoTracking()
                .OrderBy(x => x.PublisherName)
                .ToListAsync(),
            "PublisherId",
            "PublisherName",
            book?.PublisherId);
    }


    public async Task<IActionResult> Create()
    {
        await LoadSelectLists();
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Title,Isbn13,LanguageId,NumPages,PublicationDate,PublisherId")]
        Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await LoadSelectLists(book);
        return View(book);
    }


    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var book = await _context.Books.FindAsync(id);

        if (book == null)
            return NotFound();

        await LoadSelectLists(book);
        return View(book);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("BookId,Title,Isbn13,LanguageId,NumPages,PublicationDate,PublisherId")]
        Book form)
    {
        if (id != form.BookId)
            return NotFound();

        if (ModelState.IsValid)
        {
            var book = await _context.Books.FindAsync(id);

            if (book == null)
                return NotFound();


            book.Title = form.Title;
            book.Isbn13 = form.Isbn13;
            book.LanguageId = form.LanguageId;
            book.NumPages = form.NumPages;
            book.PublicationDate = form.PublicationDate;
            book.PublisherId = form.PublisherId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Books.AnyAsync(b => b.BookId == id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        await LoadSelectLists(form);
        return View(form);
    }


    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var book = await _context.Books
            .Include(b => b.Language)
            .Include(b => b.Publisher)
            .Include(b => b.Authors)
            .FirstOrDefaultAsync(b => b.BookId == id);

        if (book == null)
            return NotFound();

        return View(book);
    }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _context.Books
            .Include(b => b.Authors)
            .FirstOrDefaultAsync(b => b.BookId == id);

        if (book == null)
            return NotFound();


        book.Authors.Clear();

        _context.Books.Remove(book);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            TempData["Error"] =
                $"Nie można usunąć książki „{book.Title}” – występuje w zamówieniach.";

            return RedirectToAction(nameof(Details), new { id });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> LoadingTest()
    {
        // Lazy Loading
        var lazyBooks = await _context.Books
            .Where(b => b.Authors.Any())
            .OrderBy(b => b.BookId)
            .Take(5)
            .ToListAsync();

        var lazy = lazyBooks
            .Select(b => $"{b.BookId}: {b.Authors.Count} autorów")
            .ToList();

        _context.ChangeTracker.Clear();

        // Eager Loading
        var eagerBooks = await _context.Books
            .Where(b => b.Authors.Any())
            .Include(b => b.Authors)
            .AsSplitQuery()
            .OrderBy(b => b.BookId)
            .Take(5)
            .ToListAsync();

        var eager = eagerBooks
            .Select(b => $"{b.BookId}: {b.Authors.Count} autorów")
            .ToList();

        return Content(
            "LAZY LOADING:\n" + string.Join("\n", lazy) +
            "\n\nEAGER LOADING:\n" + string.Join("\n", eager),
            "text/plain");
    }

}
