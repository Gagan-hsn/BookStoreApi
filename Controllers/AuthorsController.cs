using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStoreApi.Data;
using BookStoreApi.Models;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly AppDbContext _ctx;
    public AuthorsController(AppDbContext ctx) => _ctx = ctx;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Author>>> GetAuthors()
    {
        return await _ctx.Authors.Include(a => a.Books).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Author>> GetAuthor(int id)
    {
        var author = await _ctx.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);
        if (author == null) return NotFound();
        return author;
    }

    [HttpPost]
    public async Task<ActionResult<Author>> CreateAuthor(Author author)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        _ctx.Authors.Add(author);
        await _ctx.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, author);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAuthor(int id, Author author)
    {
        if (id != author.Id) return BadRequest();
        _ctx.Entry(author).State = EntityState.Modified;
        try { await _ctx.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _ctx.Authors.AnyAsync(a => a.Id == id)) return NotFound();
            throw;
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuthor(int id)
    {
        var author = await _ctx.Authors.FindAsync(id);
        if (author == null) return NotFound();
        _ctx.Authors.Remove(author);
        await _ctx.SaveChangesAsync();
        return NoContent();
    }

   
    [HttpGet("{authorId}/books")]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooksByAuthor(int authorId)
    {
        var exists = await _ctx.Authors.AnyAsync(a => a.Id == authorId);
        if (!exists) return NotFound(new { message = "Author not found" });
        var books = await _ctx.Books.Where(b => b.AuthorId == authorId).ToListAsync();
        return Ok(books);
    }
}
