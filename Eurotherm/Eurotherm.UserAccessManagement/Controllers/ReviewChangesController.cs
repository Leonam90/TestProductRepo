using Eurotherm.SecMan.BL;
using Eurotherm.SecMan.Model.Common.Constants;
using Eurotherm.SecMan.Model.DTOs.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Net.Http;

namespace Eurotherm.UserAccessManagement.Controllers
{
    [ApiController]
    public class ReviewChangesController : ControllerBase
    {
        private readonly IReviewerBl _reviewerBl;
        private readonly IHttpContextAccessor _httpContext;

        public ReviewChangesController(IReviewerBl reviewerBl,IHttpContextAccessor httpContext)
        {
            _reviewerBl = reviewerBl;
            _httpContext = httpContext;
        }


        [HttpGet("unsaved-changes")]
        public async Task<ActionResult> GetUnsavedChanges()
        {
            ServiceResponse<JObject> res = await _reviewerBl.ReadJsonData();
            return Ok(res.Data);
        }



        [HttpPost("save-changes")]
        public async Task<ActionResult> SaveChanges(JObject model)
        {
            ApiResponse res = await _reviewerBl.SaveUnsavedChanges(model);
            if (res.StatusCode == HttpStatusCode.InternalServerError)
            {
                return Problem(res.Message, type: ResponseConstants.GetTypeUrl(_httpContext.HttpContext, "internal-server-error"), title: ResponseConstants.Status500InternalServerError);
            }
            return NoContent();
        }


        [HttpPut("save-changes")]
        public async Task<ActionResult> SaveUnsavedJsonChanges(JObject model)
        {
            await _reviewerBl.SaveUnsavedJsonChanges(model);
            return NoContent();
        }
    }
}
