using Eurotherm.SecMan.Data.Repository;
using Eurotherm.SecMan.Model.Common.Constants;
using Eurotherm.SecMan.Model.DTOs.Common;
using Eurotherm.SecMan.Model.DTOs.PendingChangesManager;
using Eurotherm.SecMan.Model.DTOs.ProductDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System.IO.Abstractions;
using System.Net;

namespace Eurotherm.SecMan.BL
{
    public class ReviewerBl : IReviewerBl
    {
        private readonly IProductBl _productBl;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContext;
        private readonly IFileSystem _fileSystem;
        private readonly IUnitOfWork _unitOfWork;

        public ReviewerBl(IProductBl productBl,
                          IConfiguration configuration,
                          IHttpContextAccessor httpContext,
                          IFileSystem fileSystem,
                          IUnitOfWork unitOfWork)
        {
            _productBl = productBl;
            _configuration = configuration;
            _httpContext = httpContext;
            _fileSystem = fileSystem;
            _unitOfWork = unitOfWork;
        }


        public async Task<ServiceResponse<JObject>> ReadJsonData()
        {
            string jsonFileName = $"{_configuration.GetSection("SessionFilesPath").Value}{_httpContext.HttpContext?.User?.FindFirst(ResponseHeaders.SSOSessionId)?.Value ?? ResponseHeaders.TestSession}.json";

            string jsonString = "{}";
            if (_fileSystem.File.Exists(jsonFileName))
            {
                jsonString = await _fileSystem.File.ReadAllTextAsync(jsonFileName);
            }

            JObject? jsonObject = JsonConvert.DeserializeObject<JObject>(jsonString);

            return new(ResponseConstants.Success, HttpStatusCode.OK, jsonObject);
        }
        private static bool HasChanges(IEnumerable<object>? collection)
        {
            return collection?.Any() ?? false;
        }
        private static bool HasChanges(object? collection)
        {
            return collection != null;
        }

        public async Task<ApiResponse> SaveUnsavedJsonChanges(JObject model)
        {
            string jsonFileName = $"{_configuration.GetSection("SessionFilesPath").Value}{_httpContext.HttpContext?.User?.FindFirst(ResponseHeaders.SSOSessionId)?.Value ?? ResponseHeaders.TestSession}.json";
            if (!_fileSystem.Directory.Exists(_configuration.GetSection("SessionFilesPath").Value))
            {
                _fileSystem.Directory.CreateDirectory(_configuration.GetSection("SessionFilesPath").Value);
            }


            if (!_fileSystem.File.Exists(jsonFileName))
            {
                await _fileSystem.File.WriteAllTextAsync(jsonFileName, "{}");
            }

            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };

            string jsonText = JsonConvert.SerializeObject(model, settings);

            await _fileSystem.File.WriteAllTextAsync(jsonFileName, jsonText);
            return new(ResponseConstants.Success, HttpStatusCode.OK);
        }


        public async Task<ApiResponse> SaveUnsavedChanges(JObject model)
        {
            await _unitOfWork.BeginTransactionAsync();

            List<ApiResponse> errors = new List<ApiResponse>();
            ProductsJsonData? productsData = model.ToObject<ProductsJsonData>();
            bool shouldCommit = true;

            bool productDataHasChanges = HasChanges(productsData.Products.Create) || HasChanges(productsData.Products.Update) || HasChanges(productsData.Products.Delete);

            if (productDataHasChanges)
            {
                List<ApiResponse> res = await SaveProductData(productsData.Products);
                errors.AddRange(res);
            }

            if (errors.Exists(x => x.StatusCode != HttpStatusCode.OK && x.StatusCode != HttpStatusCode.Created))
            {
                await _unitOfWork.RollbackTransactionAsync();
                return new(ResponseConstants.NotFullyProcessed, HttpStatusCode.InternalServerError);
            }
            if (shouldCommit)
            {
                await _unitOfWork.CommitTransactionAsync();
            }

            string jsonFileName = $"{_configuration.GetSection("SessionFilesPath").Value}{_httpContext.HttpContext?.User?.FindFirst(ResponseHeaders.SSOSessionId)?.Value ?? ResponseHeaders.TestSession}.json";
            if (_fileSystem.File.Exists(jsonFileName))
            {
                _fileSystem.File.Delete(jsonFileName);
            }
            return new(ResponseConstants.Success, HttpStatusCode.OK);
        }


        private async Task<List<ApiResponse>> SaveProductData(UnsavedChanges data)
        {
            List<ApiResponse> errors = new List<ApiResponse>();

            if (data != null)
            {
                if (data.Create.Any())
                {
                    foreach (object product in data.Create)
                    {
                        if ((JObject)product != null)
                        {
                            AddProductDto? input = ((JObject)product).ToObject<AddProductDto>();
                            if (input != null)
                            {
                                var res = await _productBl.AddProduct(input, true);
                                errors.Add(new(res.Message, res.StatusCode));
                            }
                        }
                    }
                }
                if (data.Update.Any())
                {
                    foreach (UpdateData role in data.Update)
                    {
                        if ((JObject)role.NewValue != null)
                        {
                            UpdateProductDto? input = ((JObject)role.NewValue).ToObject<UpdateProductDto>();
                            if (input != null)
                            {
                                var res = await _productBl.UpdateProduct(input, role.Id, true);
                                errors.Add(new(res.Message, res.StatusCode));
                            }
                        }
                    }
                }
                if (data.Delete.Any())
                {
                    foreach (DeleteData role in data.Delete)
                    {
                        var res = await _productBl.DeleteProduct(role.Id, true);
                        errors.Add(new(res.Message, res.StatusCode));
                    }
                }
            }

            return errors.Where(x => x.StatusCode != HttpStatusCode.OK).ToList();
        }
    }
}
