using BookStoreApi.Data;
using BookStoreApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseInMemoryDatabase("BookStoreDb"));

builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        opt.JsonSerializerOptions.WriteIndented = true;
    });



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseAuthorization();
app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!ctx.Authors.Any())
    {
        var a1 = new Author { Name = "George Orwell" };
        var a2 = new Author { Name = "Jane Austen" };
        ctx.Authors.AddRange(a1, a2);
        ctx.Books.AddRange(
            new Book { Title = "1984", PublicationYear = 1949, Author = a1 },
            new Book { Title = "Animal Farm", PublicationYear = 1945, Author = a1 },
            new Book { Title = "Pride and Prejudice", PublicationYear = 1813, Author = a2 }
        );
        ctx.SaveChanges();
    }
}

app.Run();
