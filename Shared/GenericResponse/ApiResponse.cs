namespace ChopNowPresentation.GenericResponse
{
    public class ApiResponse<T>
    {
        public string Message { get; set; }
        public T Data { get; set; } 
        public int StatusCode { get; set; }      
        
        public static ApiResponse<T> Success(string message, T data)
        {
            int statusCode = 200;
            string apiMessage = message;

             return new ApiResponse<T>
            {
                 Message = apiMessage,
                 StatusCode = statusCode,
                 Data = data       
            };
        }
        public static ApiResponse<T> Failure(int statusCode, string message)
        {
            return new ApiResponse<T>
            {
                Message = message,
                StatusCode = statusCode
            };
        }
    }
}
