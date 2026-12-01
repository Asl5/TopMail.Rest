
using Microsoft.OpenApi;
using System.Text.Json.Nodes;
using Swashbuckle.AspNetCore.SwaggerGen;
using TopMail.Rest.Controllers;

namespace TopMail.Rest.Swagger;

/// <summary>
/// Adds explicit multipart/form-data request body documentation
/// for MailController.SendMultipart.
/// This is documentation-only and does not change runtime behavior.
/// </summary>
public sealed class SendMultipartRequestBodyOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (!IsTargetOperation(context))
            return;

        operation.RequestBody = new OpenApiRequestBody
        {
            Required = true,
            Content = new Dictionary<string, IOpenApiMediaType>
            {
                ["multipart/form-data"] = new OpenApiMediaType
                {
                    Schema = BuildSchema(),
                    Example = BuildExample()
                }
            }
        };
    }

    private static bool IsTargetOperation(OperationFilterContext context)
    {
        return context.MethodInfo.DeclaringType == typeof(MailController)
               && string.Equals(
                   context.MethodInfo.Name,
                   "SendMultipart",
                   StringComparison.Ordinal);
    }

    private static OpenApiSchema BuildSchema()
    {
        return new OpenApiSchema
        {
            Type = JsonSchemaType.Object,

            Required = new HashSet<string>
            {
                "mittente",
                "destinatario",
                "oggetto",
                "testoMail"
            },

            Properties = new Dictionary<string, IOpenApiSchema>(
                StringComparer.Ordinal)
            {
                ["mittente"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "Mittente richiesto della mail."
                },

                ["destinatario"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "Destinatari To separati da ',' o ';'."
                },

                ["cc"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "Destinatari Cc separati da ',' o ';'."
                },

                ["ccn"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "Destinatari Ccn/Bcc separati da ',' o ';'."
                },

                ["replyTo"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "Indirizzo reply-to opzionale."
                },

                ["oggetto"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "Oggetto della mail."
                },

                ["testoMail"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "Body mail. Per HTML usare Base64 UTF-8 con typeBody=1."
                },

                ["typeBody"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "Tipo body: 1/true/html per HTML, altrimenti testo."
                },

                ["inlineCids"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.String,
                    Description = "CID inline separati da ',' o ';' per i file inline."
                },

                ["files"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.Array,
                    Description = "Allegati standard (ripetere il campo per piu file).",

                    Items = new OpenApiSchema
                    {
                        Type = JsonSchemaType.String,
                        Format = "binary"
                    }
                },

                ["inlineFiles"] = new OpenApiSchema
                {
                    Type = JsonSchemaType.Array,
                    Description = "Immagini inline (ripetere il campo per piu file).",

                    Items = new OpenApiSchema
                    {
                        Type = JsonSchemaType.String,
                        Format = "binary"
                    }
                }
            }
        };
    }

    private static JsonNode BuildExample()
    {
        return new JsonObject
        {
            ["mittente"] = "noreply@example.com",
            ["destinatario"] = "user@example.com;user2@example.com",
            ["cc"] = "audit@example.com",
            ["ccn"] = "bcc@example.com",
            ["replyTo"] = "support@example.com",
            ["oggetto"] = "Report giornaliero",
            ["testoMail"] = "PGgxPkNpYW88L2gxPg==",
            ["typeBody"] = "1",
            ["inlineCids"] = "logo01;footer01"
        };
    }
}
