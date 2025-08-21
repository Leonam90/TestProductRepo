using Eurotherm.SecMan.Interfaces.PendingChangesManager.Helpers;
using Eurotherm.SecMan.Model.Common;
using Eurotherm.SecMan.Model.Common.Constants;
using Eurotherm.SecMan.Model.DTOs.PendingChangesManager;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.IO.Abstractions;

namespace Eurotherm.SecMan.BL.PendingChangesManager.Helpers
{
    public class FileHelper : IFileHelper
    {
        private readonly IFileSystem _fileSystem;
        private readonly IHttpContextAccessor _httpContext;
        private readonly IConfiguration _configuration;


        public FileHelper(IFileSystem fileSystem, IHttpContextAccessor httpContext, IConfiguration configuration)
        {
            _fileSystem = fileSystem;
            _httpContext = httpContext;
            _configuration = configuration;
        }


        public string GetSessionJsonFileName()
        {
            string? sessionId = _httpContext.HttpContext?.User?.FindFirst(ResponseHeaders.SSOSessionId)?.Value ?? ResponseHeaders.TestSession;
            string? path = _configuration.GetSection("SessionFilesPath").Value;
            return $"{path}{sessionId}.json";
        }


        public void EnsureFileExists(string jsonFileName)
        {
            string? directory = Path.GetDirectoryName(jsonFileName);
            if (!_fileSystem.Directory.Exists(directory))
            {
                _fileSystem.Directory.CreateDirectory(directory);
            }
            if (!_fileSystem.File.Exists(jsonFileName))
            {
                _fileSystem.File.WriteAllText(jsonFileName, "{}");
            }
        }


        public async Task WriteJsonToFile(string jsonFileName, object jsonObject)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy() },
                NullValueHandling = NullValueHandling.Ignore
            };

            string jsonText = JsonConvert.SerializeObject(jsonObject, settings);
            await _fileSystem.File.WriteAllTextAsync(jsonFileName, jsonText);
        }


        public async Task<string> ReadAllTextAsync(string jsonFileName)
        {
            return await _fileSystem.File.ReadAllTextAsync(jsonFileName);
        }


        public object DeserializeJson(JsonEntities entity, string jsonString)
        {
            return entity switch
            {
                JsonEntities.Product => JsonConvert.DeserializeObject<ProductsJsonData>(jsonString) ?? new ProductsJsonData(),
                _ => throw new ArgumentException($"Unsupported entity type: {entity}")
            };
        }
    }
}
