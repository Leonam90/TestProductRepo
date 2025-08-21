using Eurotherm.SecMan.Model.DTOs.Common;
using Newtonsoft.Json.Linq;

namespace Eurotherm.SecMan.BL
{
    public interface IReviewerBl
    {
        Task<ServiceResponse<JObject>> ReadJsonData();
        Task<ApiResponse> SaveUnsavedChanges(JObject model);
        Task<ApiResponse> SaveUnsavedJsonChanges(JObject model);
    }
}