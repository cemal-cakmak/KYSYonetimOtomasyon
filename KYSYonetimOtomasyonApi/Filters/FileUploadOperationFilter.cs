using Microsoft.AspNetCore.Http;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Linq;

namespace KYSYonetimOtomasyonApi.Filters
{
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var fileParameters = context.MethodInfo.GetParameters()
                .Where(p => p.ParameterType == typeof(IFormFile) || p.ParameterType == typeof(IFormFile[]))
                .ToList();

            if (fileParameters.Any())
            {
                operation.RequestBody = new OpenApiRequestBody
                {
                    Content = new Dictionary<string, OpenApiMediaType>
                    {
                        ["multipart/form-data"] = new OpenApiMediaType
                        {
                            Schema = new OpenApiSchema
                            {
                                Type = "object",
                                Properties = fileParameters.ToDictionary(
                                    p => p.Name ?? "file",
                                    p => new OpenApiSchema
                                    {
                                        Type = "string",
                                        Format = "binary"
                                    }
                                ),
                                Required = fileParameters.Where(p => !p.IsOptional).Select(p => p.Name ?? "file").ToHashSet()
                            }
                        }
                    }
                };

                // Remove file parameters from parameters list
                foreach (var param in fileParameters)
                {
                    var parameter = operation.Parameters?.FirstOrDefault(p => p.Name == param.Name);
                    if (parameter != null)
                    {
                        operation.Parameters.Remove(parameter);
                    }
                }

                // Add other form parameters
                var formParameters = context.MethodInfo.GetParameters()
                    .Where(p => p.ParameterType != typeof(IFormFile) && 
                                p.ParameterType != typeof(IFormFile[]) &&
                                p.GetCustomAttributes(typeof(Microsoft.AspNetCore.Mvc.FromFormAttribute), false).Any())
                    .ToList();

                if (formParameters.Any() && operation.RequestBody?.Content != null)
                {
                    var schema = operation.RequestBody.Content["multipart/form-data"].Schema;
                    foreach (var param in formParameters)
                    {
                        schema.Properties[param.Name ?? ""] = new OpenApiSchema
                        {
                            Type = param.ParameterType == typeof(string) ? "string" : 
                                   param.ParameterType == typeof(int) || param.ParameterType == typeof(int?) ? "integer" :
                                   param.ParameterType == typeof(bool) || param.ParameterType == typeof(bool?) ? "boolean" :
                                   "string"
                        };
                    }
                }
            }
        }
    }
}

