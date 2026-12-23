namespace Ai_Shop.APIs.Errors
{
    public class ApiValidationResponse :ApiResponse
    {
        public IEnumerable<string> Errors { get; set; }

        public ApiValidationResponse() : base(400) //" a Bad Request , you have made"
        {
            Errors = new List<string>();
        }
    }
}
