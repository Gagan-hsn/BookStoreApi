using System.ComponentModel.DataAnnotations;

namespace BookStoreApi.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public int PublicationYear { get; set; }

        [Required]
        public int AuthorId { get; set; }
        public Author? Author { get; set; }
    }
}
