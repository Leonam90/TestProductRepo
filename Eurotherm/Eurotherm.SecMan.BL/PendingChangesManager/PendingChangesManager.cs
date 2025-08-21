using Eurotherm.SecMan.Interfaces.PendingChangesManager.Helpers;
using Eurotherm.SecMan.Model.Common;
using Eurotherm.SecMan.Model.Common.Constants;
using Eurotherm.SecMan.Model.DTOs.Common;
using Eurotherm.SecMan.Model.DTOs.PendingChangesManager;
using Newtonsoft.Json;
using System.Net;

namespace Eurotherm.SecMan.BL.PendingChangesManager
{
    public class PendingChangesManager : IPendingChangesManager
    {
        private readonly IFileHelper _fileHelper;
        private readonly IPendingChangesManagerHelper _helper;

        public PendingChangesManager(IFileHelper fileHelper, IPendingChangesManagerHelper helper)
        {
            _fileHelper = fileHelper;
            _helper = helper;
        }

        public async Task<ApiResponse> AddToSessionJsonAsync(object data, JsonEntities entity, JsonSubEntities subEntity = JsonSubEntities.Common)
        {
            UnsavedChanges jsonObject = new UnsavedChanges();
            jsonObject.Create.Add(data);

            string res = await WriteToSessionJson(jsonObject, entity, subEntity);
            if (res == ResponseConstants.Success)
                return new(ResponseConstants.Success, HttpStatusCode.OK);
            else
                return new(res, HttpStatusCode.Conflict);
        }


        private async Task<string> WriteToSessionJson(UnsavedChanges unSavedChanges, JsonEntities entity, JsonSubEntities subEntity = JsonSubEntities.Common)
        {
            string jsonFileName = _fileHelper.GetSessionJsonFileName();
            _fileHelper.EnsureFileExists(jsonFileName);

            string jsonString = await _fileHelper.ReadAllTextAsync(jsonFileName);
            object jsonObject = _fileHelper.DeserializeJson(entity, jsonString);

            string res = ProcessUnsavedChanges(unSavedChanges, entity, jsonObject, subEntity);

            await _fileHelper.WriteJsonToFile(jsonFileName, jsonObject);

            return res;
        }


        private string ProcessUnsavedChanges(UnsavedChanges unSavedChanges, JsonEntities entity, object jsonObject, JsonSubEntities subEntity)
        {
            string res = ResponseConstants.Success;
            if (entity == JsonEntities.Product && jsonObject is ProductsJsonData productJsonData)
            {
                ConcatenateValidationResult isProcessed = ProcessProductChanges(unSavedChanges, productJsonData);
                if (!isProcessed.Status && isProcessed.Index == 1)
                    res = ResponseConstants.ProductAlreadyExists;
            }
            return res;
        }


        private ConcatenateValidationResult ProcessProductChanges(UnsavedChanges unSavedChanges, ProductsJsonData productJsonData)
        {
            ProductsUnsavedChanges? productChanges = JsonConvert.DeserializeObject<ProductsUnsavedChanges>(JsonConvert.SerializeObject(unSavedChanges));
            if (productChanges == null) return new ConcatenateValidationResult(true, 0);

            foreach (object x in productChanges.Create)
            {
                ConcatenateValidationResult obj = ConcatenateCreateObjects(productJsonData.Products, x, ["name"]);
                if (!obj.Status) return obj;
            }
            foreach (UpdateData x in productChanges.Update)
            {
                ConcatenateValidationResult obj = ConcatenateUpdateObjects(productJsonData.Products, x, ["name"]);
                if (!obj.Status) return obj;
            }
            productChanges.Delete.ForEach(x => ConcatenateDeleteObjects(productJsonData.Products, x));
            return new ConcatenateValidationResult(true, 0);
        }


        public ConcatenateValidationResult ConcatenateCreateObjects<T>(T jsonData, object x, string[] comparePropertyName) where T : UnsavedChanges
        {
            foreach (string obj in comparePropertyName)
            {
                int existingIndex = _helper.GetExistingCreateIndex(jsonData, x, obj);
                int existingUpdateIndex = _helper.GetExistingUpdateIndex(jsonData, x, obj);

                if ((existingIndex != -1 || existingUpdateIndex != -1) && obj == "name") return new ConcatenateValidationResult(false, 1);
            }
            AddCreateObject(jsonData, x);
            return new ConcatenateValidationResult(true, 0);
        }

        private bool AddCreateObject<T>(T jsonData, object x) where T : UnsavedChanges
        {
            Dictionary<string, object> properties = _helper.ConvertToPropertiesDictionary(x);
            if (properties == null || properties.Count == 0) return false;
            jsonData.Create.Add(properties);
            return true;
        }


        public ConcatenateValidationResult ConcatenateUpdateObjects<T>(T jsonData, UpdateData updateData, string[] comparePropertyName = null) where T : UnsavedChanges
        {
            IEnumerable<UpdateData> dataExceptCurrentData = _helper.GetDataExceptCurrent(jsonData, updateData);

            foreach (string obj in comparePropertyName)
            {

                int existingIndex = _helper.GetExistingIndex(dataExceptCurrentData, updateData, obj);
                int existingAddIndex = _helper.GetExistingAddIndex(jsonData, updateData, obj);

                if ((existingIndex != -1 || existingAddIndex != -1) && obj == "name") return new ConcatenateValidationResult(false, 1);
            }

            MergeOrAddUpdateData(jsonData, updateData);
            return new ConcatenateValidationResult(true, 0);
        }


        private bool MergeOrAddUpdateData<T>(T jsonData, UpdateData updateData) where T : UnsavedChanges
        {
            Dictionary<string, object> newData = _helper.ConvertToDictionary(updateData.NewValue);
            Dictionary<string, object> oldData = _helper.ConvertToDictionary(updateData.OldValue);

            if (newData == null || newData.Count == 0) return true;

            UpdateData? existingData = jsonData?.Update?.Find(a => a.Id == updateData.Id);

            if (existingData != null)
            {
                MergeExistingData(existingData, newData, oldData, jsonData);
            }
            else
            {
                AddNewUpdateData(jsonData, updateData, newData, oldData);
            }

            return true;
        }


        private void MergeExistingData(UpdateData existingData, Dictionary<string, object> newData, Dictionary<string, object> oldData, UnsavedChanges jsonData)
        {
            Dictionary<string, object> existingNewData = _helper.ConvertToDictionary(existingData.NewValue);
            Dictionary<string, object> existingOldData = _helper.ConvertToDictionary(existingData.OldValue);

            _helper.UpdateExistingData(existingNewData, existingOldData, newData);

            if (existingNewData.Count == 0)
            {
                jsonData.Update?.Remove(existingData);
                _helper.AppendHeader(ResponseHeaders.ObjectRevert, "true");
            }
            else
            {
                existingData.NewValue = existingNewData;
            }
        }

        private void AddNewUpdateData<T>(T jsonData, UpdateData updateData, Dictionary<string, object> newData, Dictionary<string, object> oldData) where T : UnsavedChanges
        {
            Dictionary<string, object> newEntryData = new Dictionary<string, object>();
            _helper.UpdateExistingData(newEntryData, oldData, newData);

            if (newEntryData.Count > 0)
            {
                updateData.NewValue = newEntryData;
                jsonData.Update?.Add(updateData);
            }
        }


        private static void ConcatenateDeleteObjects<T>(T jsonData, DeleteData x) where T : UnsavedChanges
        {
            if (!jsonData.Delete.Exists(a => a.Id == x.Id))
            {
                jsonData.Delete.Add(x);
            }
        }


        public async Task<ApiResponse> UpdateToSessionJsonAsync(object data, JsonEntities entity, object originalEntity, ulong id, string name, JsonSubEntities subEntity = JsonSubEntities.Common)
        {
            UnsavedChanges jsonObject = new UnsavedChanges();

            Dictionary<string, object> changes = _helper.GetChangedProperties(originalEntity, data);
            if (changes.Count != 0)
            {
                jsonObject.Update.Add(new UpdateData
                {
                    NewValue = changes,
                    OldValue = originalEntity,
                    Name = name,
                    Id = id,
                });
            }

            string res = await WriteToSessionJson(jsonObject, entity, subEntity);
            if (res == ResponseConstants.Success)
                return new(ResponseConstants.Success, HttpStatusCode.OK);
            else
                return new(res, HttpStatusCode.Conflict);
        }
        public async Task DeleteFromSessionJsonAsync(JsonEntities entity, ulong id, string name, JsonSubEntities subEntity = JsonSubEntities.Common)
        {
            UnsavedChanges jsonObject = new UnsavedChanges();

            jsonObject.Delete.Add(new DeleteData
            {
                Name = name,
                Id = id,
            });

            await WriteToSessionJson(jsonObject, entity, subEntity);
        }
    }
}
