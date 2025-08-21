using Eurotherm.SecMan.Model.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Interfaces.PendingChangesManager.Helpers
{
    public interface IFileHelper
    {
        object DeserializeJson(JsonEntities entity, string jsonString);
        void EnsureFileExists(string jsonFileName);
        string GetSessionJsonFileName();
        Task<string> ReadAllTextAsync(string jsonFileName);
        Task WriteJsonToFile(string jsonFileName, object jsonObject);
    }
}
