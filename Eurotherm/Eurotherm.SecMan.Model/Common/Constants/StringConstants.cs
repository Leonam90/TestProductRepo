using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Model.Common.Constants
{
    public static class ResponseUrlType
    {
        public const string Conflict = "conflict";
        public const string Unauthorized = "unauthorized";
        public const string Forbidden = "forbidden";
        public const string ServerError = "internal-server-error";
        public const string ValidationError = "validation-error";
        public const string NotFound = "not-found";

    }
}
