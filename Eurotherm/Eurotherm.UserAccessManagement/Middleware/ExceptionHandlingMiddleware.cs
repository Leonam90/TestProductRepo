using Eurotherm.SecMan.Data.Repository;
using Eurotherm.SecMan.Model.Common.Constants;
using Eurotherm.SecMan.Model.DTOs.Common;
using Eurotherm.UserAccessManagement.Handler;
using MediatR;
using Microsoft.AspNetCore.Http.Extensions;
using Newtonsoft.Json;
using System.Net;

namespace Eurotherm.UserAccessManagement.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _env;
        private readonly IMediator _mediator;


        /// <summary>
        /// ExceptionHandlingMiddleware
        /// </summary>
        /// <param name="next"></param>
        /// <param name="env"></param>
        /// <param name="mediator"></param>
        public ExceptionHandlingMiddleware(RequestDelegate next,
                                           IWebHostEnvironment env, IMediator mediator)
        {
            _next = next;
            _env = env;
            _mediator = mediator;
        }

        /// <summary>
        /// InvokeAsync
        /// </summary>
        /// <param name="context"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext context, IUnitOfWork unitOfWork)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, unitOfWork);
            }
        }


        private Task HandleExceptionAsync(HttpContext context, Exception exception, IUnitOfWork unitOfWork)
        {
            _mediator.Send(new ErrorLogCommand
            {
                Message = $"Exception occurred on API: {context.Request.Path}, URL: {context.Request.GetEncodedUrl()}",
                Exception = exception
            });


            if (unitOfWork != null)
            {
                unitOfWork.RollbackTransactionAsync();
            }

            CommonResponse response;
            response = new CommonResponse
            {
                Status = HttpStatusCode.InternalServerError,
                Type = ResponseConstants.GetTypeUrl(context, "internal-server-error"),
                Title = "Internal Server Error",
                Detail = $"{exception.Message}"
            };
            response.Detail = $"{exception.Message}\n {exception.InnerException}";

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            string jsonResponse = JsonConvert.SerializeObject(response);
            return context.Response.WriteAsync(jsonResponse);
        }
    }

}
