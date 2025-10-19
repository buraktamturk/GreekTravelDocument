using System.Text.Json.Serialization;
using GreekTravelDocument.Models;

namespace GreekTravelDocument;

[JsonSourceGenerationOptions()]
[JsonSerializable(typeof(WpPage))]
internal partial class SourceGenerationContext : JsonSerializerContext
{
    
}