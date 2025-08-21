using Eurotherm.SecMan.Model.CustomModelBinders;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Model.DTOs.ProductDtos
{
    public class ProductsFilterDto
    {
        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("offset")]
        [ModelBinder(BinderType = typeof(CustomIntBinder))]
        public int? Offset
        {
            get => _offset ?? 0;
            set => _offset = value;
        }

        private int? _offset = 0;

        [JsonProperty("limit")]
        [ModelBinder(BinderType = typeof(CustomIntBinder))]
        public int? Limit
        {
            get => _limit ?? 500;
            set => _limit = value;
        }

        private int? _limit = 500;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            HashSet<string> allowedStatuses = new HashSet<string> { "active", "inactive", "retired", "locked", "all" };

            if (Limit < 0)
            {
                yield return new ValidationResult("Invalid limit value", new[] { $"{char.ToLower(nameof(Limit)[0])}{nameof(Limit)[1..]}" });
            }

            if (Offset < 0)
            {
                yield return new ValidationResult("Invalid offset value", new[] { $"{char.ToLower(nameof(Offset)[0])}{nameof(Offset)[1..]}" });
            }
        }
    }
}
