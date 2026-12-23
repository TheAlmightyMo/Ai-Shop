namespace Ai_Shop.APIs.Dtos
{
    public class LogoToReturnDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTimeOffset DateofCreation { get; set; } 
        public string PictureUrl { get; set; }
        public int Quantity { get; set; }
        public decimal Cost { get; set; }
        
    }
}
