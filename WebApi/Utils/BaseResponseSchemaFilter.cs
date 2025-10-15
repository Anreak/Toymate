using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos; // Make sure this namespace is correct

public class BaseResponseSchemaFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        // 1. Get the ProducesResponseType attributes from the action method
        var responseAttributes = context.MethodInfo.GetCustomAttributes<ProducesResponseTypeAttribute>(true);

        if (!responseAttributes.Any()) return;

        // 2. Iterate through all documented responses (e.g., 200, 201, 400)
        foreach (var responseAttribute in responseAttributes)
        {
            var statusCode = responseAttribute.StatusCode.ToString();
            var responseType = responseAttribute.Type;

            // We only need to process status codes that successfully return data (e.g., 200, 201)
            // and where a specific type was defined (not just a status code like 404/204)
            if (responseType == null || !statusCode.StartsWith("2")) continue;

            // 3. Ensure the operation has the response defined
            if (!operation.Responses.TryGetValue(statusCode, out OpenApiResponse openApiResponse)) continue;

            // 4. Get the schema for the BaseResponseDto (the wrapper)
            var wrapperSchema = context.SchemaGenerator.GenerateSchema(typeof(BaseResponseDto), context.SchemaRepository);

            // 5. Create the Generic Response Type
            // This is the core logic: Tries to find the Data property and replace its schema
            // with the one specified in the [ProducesResponseType(typeof(T))]
            if (wrapperSchema.Properties.TryGetValue("data", out OpenApiSchema dataSchema))
            {
                // This creates a concrete Generic Schema, e.g., BaseResponseDto<ProductModel>
                var responseSchema = new OpenApiSchema
                {
                    Type = "object",
                    Properties = new Dictionary<string, OpenApiSchema>(wrapperSchema.Properties)
                };

                // Replace the generic 'object' schema of 'Data' with the specific 'T' schema
                responseSchema.Properties["data"] = context.SchemaGenerator.GenerateSchema(responseType, context.SchemaRepository);

                // 6. Update the Swagger response definition
                openApiResponse.Content["application/json"].Schema = responseSchema;
            }
        }
    }
}