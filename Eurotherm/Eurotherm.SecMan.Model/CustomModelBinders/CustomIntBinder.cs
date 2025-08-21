using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eurotherm.SecMan.Model.CustomModelBinders
{
    public class CustomIntBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            string value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).FirstValue;

            if (int.TryParse(value, out int result))
            {
                bindingContext.Result = ModelBindingResult.Success(result);
            }
            else if (string.IsNullOrEmpty(value))
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            else
            {
                bindingContext.ModelState.AddModelError($"{char.ToLower(bindingContext.ModelName[0])}{bindingContext.ModelName[1..]}", $"Invalid {char.ToLower(bindingContext.ModelName[0])}{bindingContext.ModelName[1..]} value");
            }

            return Task.CompletedTask;
        }
    }
}
