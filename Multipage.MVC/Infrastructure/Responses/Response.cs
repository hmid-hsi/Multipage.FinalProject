using Azure;
using System.Net;

namespace Multipage.MVC.Infrastructure.Responses
{
    public class Response<TResult> : IResponse<TResult>
    {
        public Response(TResult result, bool isSuccessful, string? message, string? errorMessage, HttpStatusCode httStatusCode)
        {
            Result = result;
            IsSuccessful = isSuccessful;
            Message = message;
            ErrorMessage = errorMessage;
            HttpStatusCode = httStatusCode;
        }
        public Response(List<object> result2, List<object> result1, TResult result)
        {
            Result = result;
            if (result != null)
            {
                IsSuccessful = true;
                Message = "Successful";
                ErrorMessage = string.Empty;
                HttpStatusCode = HttpStatusCode.OK;
            }
            else
            {
                IsSuccessful = false;
                Message = string.Empty;
                ErrorMessage = "Error";
                HttpStatusCode = HttpStatusCode.Ambiguous;
            }

        }
        public Response(List<object> result, string errorMessage)
        {
            IsSuccessful = false;
            Message = string.Empty;
            ErrorMessage = errorMessage;
            Result = default;
            HttpStatusCode = HttpStatusCode.Ambiguous;
        }

        public bool IsSuccessful { get; set; }
        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }
        public TResult? Result { get; set; }
        public HttpStatusCode HttpStatusCode { get; set; }
    }
}
