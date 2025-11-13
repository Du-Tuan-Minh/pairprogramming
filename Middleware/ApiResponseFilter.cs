using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using RealTimeCollaborativeApp.Constants;
using RealTimeCollaborativeApp.Dtos;
using System.Net;
public class ApiResponseFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        // Skip wrapping for Swagger, files, etc.
        if (context.Result is FileResult || context.Result is EmptyResult)
        {
            await next();
            return;
        }

        // Skip if already wrapped
        if (context.Result is ObjectResult { Value: ApiResponse<object> })
        {
            await next();
            return;
        }

        ApiResponse<object>? response = null;
        bool isSuccess = false;
        switch (context.Result)
        {
            case ObjectResult objectResult:
                isSuccess = objectResult.StatusCode is >= 200 and < 300;
                response = new ApiResponse<object>(
                    success: isSuccess,
                    statusCode: objectResult.StatusCode ?? (int)HttpStatusCode.OK,
                    message: isSuccess ? ApiMessages.Success : ApiMessages.UnexpectedError,
                    data: isSuccess ? objectResult.Value : default,
                    errors: isSuccess ? null : BuildErrorMessage(objectResult.Value)
                );
                context.Result = new JsonResult(response)
                {
                    StatusCode = objectResult.StatusCode
                };
                break;

            case JsonResult jsonResult:
                response = new ApiResponse<object>(
                    success: true,
                    statusCode: (int)HttpStatusCode.OK,
                    message: ApiMessages.Success,
                    data: jsonResult.Value
                );
                context.Result = new JsonResult(response);
                break;

            case StatusCodeResult statusResult:
                response = new ApiResponse<object>(
                    success: statusResult.StatusCode is >= 200 and < 300,
                    statusCode: statusResult.StatusCode,
                    message: statusResult.StatusCode == (int)HttpStatusCode.NoContent
                        ? ApiMessages.NoContent
                        : statusResult.StatusCode.ToString(),
                    data: null
                );
                context.Result = new JsonResult(response)
                {
                    StatusCode = statusResult.StatusCode
                };
                break;
        }

        await next();
    }

    private List<string> BuildErrorMessage(object? value)
    {
        List<string>? errorList = null;

            switch (value)
            {
                case ValidationProblemDetails vpd:
                    errorList = vpd.Errors
                        .SelectMany(e => e.Value)
                        .ToList();
                    break;

                case SerializableError se:
                    errorList = se
                        .SelectMany(e => (string[])e.Value!)
                        .ToList();
                    break;

                case ProblemDetails pd:
                    errorList = new List<string> { pd.Detail ?? pd.Title ?? "An unexpected error occurred." };
                    break;

                case string s:
                    errorList = new List<string> { s };
                    break;
                
                default:
                    errorList = new List<string> { value?.ToString() ?? "Unknown error." };
                    break;
            }
        return errorList;

    }
}


