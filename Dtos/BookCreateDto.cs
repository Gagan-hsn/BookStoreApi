namespace BookStoreApi.Dtos
{
   
    public class BookCreateDto
    {
        public string Title { get; set; } = null!;
        public int PublicationYear { get; set; }
        public int? AuthorId { get; set; }         
        public string? AuthorName { get; set; }   
    }
}
