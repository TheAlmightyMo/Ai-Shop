namespace Ai_Shop.APIs.Dtos
{
    public class ReviewToReturnDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserEmail { get; set; }
        public int Rate { get; set; }
        public ICollection<string> Comments { get; set; } = new List<string>();
    }
}
