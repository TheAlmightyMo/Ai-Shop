namespace Ai_Shop.APIs.Errors
{
    public class ApiResponse
    {
        public int SatusCode { get; set; }
        public string? Message { get; set; }

        public ApiResponse(int satusCode, string? message = null)
        {
            SatusCode = satusCode;
            Message = message ?? GetDefaultMessageStatusCode(satusCode);
        }
        private string? GetDefaultMessageStatusCode(int satusCode)
        {
            return satusCode switch
            {
                400 => "a Bad Request , you have made",
                401 => "you are not Authreiezd ",
                404 => "Request Not Found",
                500 => "There is Server Erorr , Errors are the path to th edark side",
                _ => null
            };
            // switch exeprsion in C# 8
        }
    }
}
