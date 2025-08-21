using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Model.DTOs.PendingChangesManager
{
    public class UnsavedChanges
    {
        [JsonProperty("create")]
        public List<object>? Create { get; set; } = new List<object> { };

        [JsonProperty("update")]
        public List<UpdateData>? Update { get; set; } = new List<UpdateData> { };

        [JsonProperty("delete")]
        public List<DeleteData>? Delete { get; set; } = new List<DeleteData> { };
    }

    public class UpdateData
    {
        [JsonProperty("id")]
        public ulong Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("oldValue")]
        public object OldValue { get; set; }

        [JsonProperty("newValue")]
        public object NewValue { get; set; }
    }


    public class DeleteData
    {
        [JsonProperty("id")]
        public ulong Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

    }


    public class ProductsJsonData
    {
        [JsonProperty("products")]
        public ProductsUnsavedChanges Products { get; set; } = new ProductsUnsavedChanges();
    }


    public class ProductsUnsavedChanges : UnsavedChanges
    {

    }


    public class ConcatenateValidationResult
    {
        public bool Status { get; set; }
        public int Index { get; set; }

        public ConcatenateValidationResult(bool status, int index)
        {
            Status = status;
            Index = index;
        }
    }
}
