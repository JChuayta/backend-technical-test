using FastEndpoints;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace Payments.API.Swagger;

public class QueryParamOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (!context.ApiDescription.HttpMethod.Equals("GET", StringComparison.OrdinalIgnoreCase))
            return;

        var requestType = GetRequestTypeFromContext(context);
        if (requestType == null)
            return;

        operation.RequestBody = null;

        var properties = requestType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var property in properties)
        {
            var hasQueryParam = property.GetCustomAttribute<QueryParamAttribute>() != null ||
                                        property.GetCustomAttribute<Microsoft.AspNetCore.Mvc.FromQueryAttribute>() != null;

            if (hasQueryParam)
            {
                var paramName = property.Name;

                var fromQueryAttr = property.GetCustomAttribute<Microsoft.AspNetCore.Mvc.FromQueryAttribute>();
                if (fromQueryAttr?.Name != null)
                {
                    paramName = fromQueryAttr.Name;
                }

                var paramDescription = $"Query parameter: {property.Name}";

                var existingParam = operation.Parameters?.FirstOrDefault(p =>
                    p.Name.Equals(paramName, StringComparison.OrdinalIgnoreCase));

                if (existingParam == null)
                {
                    var openApiParameter = new OpenApiParameter
                    {
                        Name = paramName,
                        In = ParameterLocation.Query,
                        Required = false,
                        Description = paramDescription,
                        Schema = GetSchemaForType(property.PropertyType)
                    };

                    operation.Parameters ??= new List<OpenApiParameter>();
                    operation.Parameters.Add(openApiParameter);
                }
            }
        }
    }

    private Type? GetRequestTypeFromContext(OperationFilterContext context)
    {
        var methodInfo = context.MethodInfo;
        var endpointType = methodInfo.DeclaringType;

        if (endpointType == null)
            return null;

        var baseType = endpointType.BaseType;
        while (baseType != null)
        {
            if (baseType.IsGenericType)
            {
                var genericTypeDef = baseType.GetGenericTypeDefinition();
                if (genericTypeDef.Name.StartsWith("Endpoint") ||
                    genericTypeDef.FullName?.Contains("FastEndpoints.Endpoint") == true)
                {
                    var args = baseType.GetGenericArguments();
                    if (args.Length > 0)
                    {
                        return args[0];
                    }
                }
            }
            baseType = baseType.BaseType;
        }

        var apiDescription = context.ApiDescription;
        var parameterDescriptor = apiDescription.ParameterDescriptions.FirstOrDefault();

        return parameterDescriptor?.Type;
    }

    private OpenApiSchema GetSchemaForType(Type type)
    {
        if (type == typeof(Guid) || type == typeof(Guid?))
        {
            return new OpenApiSchema
            {
                Type = "string",
                Format = "uuid"
            };
        }
        else if (type == typeof(string))
        {
            return new OpenApiSchema { Type = "string" };
        }
        else if (type == typeof(int) || type == typeof(int?))
        {
            return new OpenApiSchema { Type = "integer", Format = "int32" };
        }
        else if (type == typeof(long) || type == typeof(long?))
        {
            return new OpenApiSchema { Type = "integer", Format = "int64" };
        }
        else if (type == typeof(decimal) || type == typeof(decimal?) ||
                 type == typeof(double) || type == typeof(double?) ||
                 type == typeof(float) || type == typeof(float?))
        {
            return new OpenApiSchema { Type = "number" };
        }
        else if (type == typeof(bool) || type == typeof(bool?))
        {
            return new OpenApiSchema { Type = "boolean" };
        }
        else if (type == typeof(DateTime) || type == typeof(DateTime?))
        {
            return new OpenApiSchema { Type = "string", Format = "date-time" };
        }
        else if (type == typeof(DateOnly) || type == typeof(DateOnly?))
        {
            return new OpenApiSchema { Type = "string", Format = "date" };
        }

        return new OpenApiSchema { Type = "string" };
    }
}

