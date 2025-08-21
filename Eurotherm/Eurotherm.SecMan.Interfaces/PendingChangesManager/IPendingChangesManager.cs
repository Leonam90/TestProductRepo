using Eurotherm.SecMan.Model.Common;
using Eurotherm.SecMan.Model.DTOs.Common;

namespace Eurotherm.SecMan.BL.PendingChangesManager
{
    public interface IPendingChangesManager
    {
        Task<ApiResponse> AddToSessionJsonAsync(object data, JsonEntities entity, JsonSubEntities subEntity = JsonSubEntities.Common);
        Task DeleteFromSessionJsonAsync(JsonEntities entity, ulong id, string name, JsonSubEntities subEntity = JsonSubEntities.Common);
        Task<ApiResponse> UpdateToSessionJsonAsync(object data, JsonEntities entity, object originalEntity, ulong id, string name, JsonSubEntities subEntity = JsonSubEntities.Common);
    }
}