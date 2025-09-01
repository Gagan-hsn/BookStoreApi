using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStoreApi.Data;
using BookStoreApi.Models;
using BookStoreApi.Dtos;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly AppDbContext _ctx;
    public BooksController(AppDbContext ctx) => _ctx = ctx;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks()
    {
        return await _ctx.Books.Include(b => b.Author).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetBook(int id)
    {
        var book = await _ctx.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
        if (book == null) return NotFound();
        return book;
    }

    [HttpPost]
    public async Task<ActionResult<Book>> CreateBook(BookCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest(new { message = "Title is required" });

        Author? author = null;
        if (dto.AuthorId.HasValue)
        {
            author = await _ctx.Authors.FindAsync(dto.AuthorId.Value);
            if (author == null) return BadRequest(new { message = "AuthorId is invalid" });
        }
        else if (!string.IsNullOrWhiteSpace(dto.AuthorName))
        {
            author = new Author { Name = dto.AuthorName };
            _ctx.Authors.Add(author);
            await _ctx.SaveChangesAsync(); 
        }
        else
        {
            return BadRequest(new { message = "AuthorId or AuthorName required" });
        }

        var book = new Book
        {
            Title = dto.Title,
            PublicationYear = dto.PublicationYear,
            AuthorId = author.Id
        };

        _ctx.Books.Add(book);
        await _ctx.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBook(int id, Book updated)
    {
        if (id != updated.Id) return BadRequest();
        var existsAuthor = await _ctx.Authors.AnyAsync(a => a.Id == updated.AuthorId);
        if (!existsAuthor) return BadRequest(new { message = "AuthorId invalid" });

        _ctx.Entry(updated).State = EntityState.Modified;
        try { await _ctx.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _ctx.Books.AnyAsync(b => b.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _ctx.Books.FindAsync(id);
        if (book == null) return NotFound();
        _ctx.Books.Remove(book);
        await _ctx.SaveChangesAsync();
        return NoContent();
    }
}
