using Eurotherm.SecMan.Interfaces.PendingChangesManager.Helpers;
using Eurotherm.SecMan.Model.Common.Constants;
using Eurotherm.SecMan.Model.DTOs.PendingChangesManager;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.BL.PendingChangesManager.Helpers
{
    public class PendingChangesManagerJSONHelper : IPendingChangesManagerHelper
    {
        private readonly IHttpContextAccessor _httpContext;

        public PendingChangesManagerJSONHelper(IHttpContextAccessor httpContext)
        {
            _httpContext = httpContext;
        }
        public int GetExistingCreateIndex<T>(T jsonData, object x, string comparePropertyName) where T : UnsavedChanges
        {
            return jsonData.Create.FindIndex(a =>
            {
                string? currentValue = ((JObject)a)?.GetValue(comparePropertyName)?.ToString().ToLower();
                string? updateValue = ((JObject)x)?.GetValue(comparePropertyName)?.ToString().ToLower();

                if (string.IsNullOrEmpty(currentValue) || string.IsNullOrEmpty(updateValue))
                {
                    return false;
                }
                return string.Equals(currentValue, updateValue, StringComparison.OrdinalIgnoreCase);
            });
        }


        public int GetExistingUpdateIndex<T>(T jsonData, object x, string comparePropertyName) where T : UnsavedChanges
        {
            return jsonData.Update.ToList().FindIndex(d =>
            {
                string? currentValue = ((JObject)d.NewValue)?.GetValue(comparePropertyName)?.ToString().ToLower();
                string? updateValue = ((JObject)x)?.GetValue(comparePropertyName)?.ToString().ToLower();

                if (string.IsNullOrEmpty(currentValue) || string.IsNullOrEmpty(updateValue))
                {
                    return false;
                }
                return string.Equals(currentValue, updateValue, StringComparison.OrdinalIgnoreCase);
            });
        }


        public Dictionary<string, object> ConvertToPropertiesDictionary(object x)
        {
            Dictionary<string, object>? properties = ((JObject)x).ToObject<Dictionary<string, object>>();
            if (properties == null) return null;

            List<string> keysToRemove = properties
                .Where(kvp => string.IsNullOrWhiteSpace(Convert.ToString(kvp.Value)))
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (string? key in keysToRemove)
            {
                properties.Remove(key);
            }

            return properties;
        }

        public IEnumerable<UpdateData> GetDataExceptCurrent<T>(T jsonData, UpdateData updateData) where T : UnsavedChanges
        {
            return jsonData.Update.Where(x => x.Id != updateData.Id);
        }


        public int GetExistingIndex(IEnumerable<UpdateData> dataExceptCurrentData, UpdateData updateData, string comparePropertyName)
        {
            return dataExceptCurrentData.ToList().FindIndex(d =>
            {
                if (comparePropertyName?.ToLower() == "deviceid")
                {
                    int? currentDeviceId = ((JObject)d.NewValue)?.GetValue(comparePropertyName)?.ToObject<int?>();
                    int? updateDeviceId = ((JObject)updateData.NewValue)?.GetValue(comparePropertyName)?.ToObject<int?>();

                    if (updateDeviceId == 0)
                    {
                        return false;
                    }
                    if (!currentDeviceId.HasValue || !updateDeviceId.HasValue)
                    {
                        return false;
                    }
                    return currentDeviceId.Value == updateDeviceId.Value;
                }
                string? currentValue = ((JObject)d.NewValue)?.GetValue(comparePropertyName)?.ToString().ToLower();
                string? updateValue = ((JObject)updateData.NewValue)?.GetValue(comparePropertyName)?.ToString().ToLower();
                if (string.IsNullOrEmpty(currentValue) || string.IsNullOrEmpty(updateValue))
                {
                    return false;
                }
                return string.Equals(currentValue, updateValue, StringComparison.OrdinalIgnoreCase);
            });
        }


        public int GetExistingAddIndex<T>(T jsonData, UpdateData updateData, string comparePropertyName) where T : UnsavedChanges
        {
            return jsonData.Create.ToList().FindIndex(d =>
            {
                if (comparePropertyName?.ToLower() == "deviceid")
                {
                    int? currentDeviceId = ((JObject)d)?.GetValue(comparePropertyName)?.ToObject<int?>();
                    int? updateDeviceId = ((JObject)updateData.NewValue)?.GetValue(comparePropertyName)?.ToObject<int?>();
                    if (updateDeviceId == 0)
                    {
                        return false;
                    }
                    if (!currentDeviceId.HasValue || !updateDeviceId.HasValue)
                    {
                        return false;
                    }
                    return currentDeviceId.Value == updateDeviceId.Value;
                }
                string? currentValue = ((JObject)d)?.GetValue(comparePropertyName)?.ToString().ToLower();
                string? updateValue = ((JObject)updateData.NewValue)?.GetValue(comparePropertyName)?.ToString().ToLower();
                if (string.IsNullOrEmpty(currentValue) || string.IsNullOrEmpty(updateValue))
                {
                    return false;
                }
                return string.Equals(currentValue, updateValue, StringComparison.OrdinalIgnoreCase);
            });
        }


        public Dictionary<string, object> ConvertToDictionary(object value)
        {
            // Convert Any given object into Dictionary
            return value is JObject jObject ? jObject.ToObject<Dictionary<string, object>>() : new Dictionary<string, object>();
        }


        public void UpdateExistingData(Dictionary<string, object> existingNewData, Dictionary<string, object> existingOldData, Dictionary<string, object> newData)
        {
            foreach (string key in newData.Keys)
            {
                if (existingOldData.ContainsKey(key) && AreValuesEquivalent(existingOldData[key], newData[key]))
                {
                    existingNewData.Remove(key);
                    AppendHeader(ResponseHeaders.FieldRevert, "true");
                }
                else
                {
                    existingNewData[key] = newData[key];
                }
            }
        }


        public bool AreValuesEquivalent(object oldValue, object newValue)
        {
            if (oldValue is string oldString && newValue is string newString)
            {
                return oldString == newString;
            }

            if (oldValue is IEnumerable oldEnumerable && newValue is IEnumerable newEnumerable)
            {
                List<object> oldList = oldEnumerable.Cast<object>().ToList();
                List<object> newList = newEnumerable.Cast<object>().ToList();

                if (oldList.Count != newList.Count)
                    return false;

                for (int i = 0; i < oldList.Count; i++)
                {
                    if (!JsonConvert.SerializeObject(oldList[i])
                            .Equals(JsonConvert.SerializeObject(newList[i])))
                        return false;
                }

                return true;
            }

            return Equals(oldValue, newValue);
        }


        public void AppendHeader(string headerName, string headerValue)
        {
            // Adds a custom header to the HTTP response if it doesn't already exist.
            if (!_httpContext.HttpContext.Response.Headers.Any(x => x.Key == headerName))
            {
                _httpContext.HttpContext.Response.Headers.Append(headerName, headerValue);
            }
        }


        public Dictionary<string, object> GetChangedProperties<T>(T oldObject, T newObject)
        {
            Dictionary<string, object> changedProperties = new Dictionary<string, object>();

            if (newObject == null) return changedProperties;

            PropertyInfo[] properties = newObject.GetType().GetProperties();

            foreach (PropertyInfo property in properties)
            {
                ProcessProperty(oldObject, newObject, property, changedProperties);
            }

            return changedProperties;
        }


        private static void ProcessProperty<T>(T oldObject, T newObject, PropertyInfo property, Dictionary<string, object> changedProperties)
        {
            object? oldValue = property.GetValue(oldObject);
            object? newValue = property.GetValue(newObject);

            if (newValue == null) return;

            string jsonPropertyName = GetJsonPropertyName(property);

            if (IsEnumerableProperty(oldValue, newValue))
            {
                HandleEnumerableProperty(oldValue, newValue, jsonPropertyName, changedProperties);
            }
            else
            {
                changedProperties[jsonPropertyName] = newValue;
            }
        }


        private static string GetJsonPropertyName(PropertyInfo property)
        {
            return property.GetCustomAttribute<JsonPropertyAttribute>()?.PropertyName ?? property.Name;
        }
        private static bool IsEnumerableProperty(object oldValue, object newValue)
        {
            return oldValue is IEnumerable && newValue is IEnumerable;
        }
        private static void HandleEnumerableProperty(object oldValue, object newValue, string jsonPropertyName, Dictionary<string, object> changedProperties)
        {
            HashSet<object> oldSet = ((IEnumerable)oldValue).Cast<object>().ToHashSet();
            HashSet<object> newSet = ((IEnumerable)newValue).Cast<object>().ToHashSet();

            changedProperties[jsonPropertyName] = newValue;
        }
    }
}
