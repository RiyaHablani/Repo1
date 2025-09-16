namespace WordWell.Models
{
    public class BookFilterRequest : PaginationRequest
    {
        public string? Id { get; set; }
        public string? Title { get; set; }
        public string? Author { get; set; }
        public string? Description { get; set; }
        public string? Genre { get; set; }
        public string? Publisher { get; set; }
        public int? PublicationYear { get; set; }
        public int? MinPublicationYear { get; set; }
        public int? MaxPublicationYear { get; set; }
    }
}
