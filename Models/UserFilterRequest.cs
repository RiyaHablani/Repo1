namespace WordWell.Models
{
    public class UserFilterRequest : PaginationRequest
    {
        public int? Id { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }
}
