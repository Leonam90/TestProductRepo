using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Model.DTOs.ProductDtos
{
    public class ProductDto
    {
        [JsonProperty("id")]
        public ulong Id { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("price")]
        public decimal Price { get; set; }

        [JsonProperty("inStock")]
        public bool InStock { get; set; }
    }

}
