using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Model.Common.Constants
{
    public class ResponseConstants
    {
        public const string Success = "Success";
        public const string ProductAlreadyExists = "Product name already exists";

        public const string NotFound = "Not Found";
        public const string NoContent = "No Content";
        public const string Unauthorized = "Unauthorized";
        public const string Forbidden = "Forbidden";
        public const string Conflict = "Conflict";
        public const string NoDataFound = "No Data Found";

        public const string NotFullyProcessed = "Some of the operations failed";
        public const string Status500InternalServerError = "Something went wrong, please try again later";


        public static string GetTypeUrl(Microsoft.AspNetCore.Http.HttpContext context, string type)
        {
            return $"{context.Request.Scheme}://{context.Request.Host}/epm-suite/api/problem/{type.ToLower()}";
        }

    }


    public static class ResponseHeaders
    {
        public const string TotalCount = "x-total-count";
        public const string FieldRevert = "x-field-revert";
        public const string ObjectRevert = "x-object-revert";
        public const string SSOSessionId = "SSO_SESSION_ID";
        public const string JWT = "JWT";
        public const string TestSession = "TestSession";
    }
}
