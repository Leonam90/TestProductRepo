using Eurotherm.SecMan.Model.DTOs.PendingChangesManager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Interfaces.PendingChangesManager.Helpers
{
    public interface IPendingChangesManagerHelper
    {
        void AppendHeader(string headerName, string headerValue);
        Dictionary<string, object> ConvertToDictionary(object value);
        Dictionary<string, object> ConvertToPropertiesDictionary(object x);
        Dictionary<string, object> GetChangedProperties<T>(T oldObject, T newObject);
        IEnumerable<UpdateData> GetDataExceptCurrent<T>(T jsonData, UpdateData updateData) where T : UnsavedChanges;
        int GetExistingAddIndex<T>(T jsonData, UpdateData updateData, string comparePropertyName) where T : UnsavedChanges;
        int GetExistingCreateIndex<T>(T jsonData, object x, string comparePropertyName) where T : UnsavedChanges;
        int GetExistingIndex(IEnumerable<UpdateData> dataExceptCurrentData, UpdateData updateData, string comparePropertyName);
        int GetExistingUpdateIndex<T>(T jsonData, object x, string comparePropertyName) where T : UnsavedChanges;
        void UpdateExistingData(Dictionary<string, object> existingNewData, Dictionary<string, object> existingOldData, Dictionary<string, object> newData);
    }
}
