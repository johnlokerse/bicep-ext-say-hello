using Azure.Bicep.Types.Concrete;
using Bicep.Local.Extension.Types.Attributes;

namespace SayHelloExtension.Models;

public class SayHelloToIdentifiers
{
    [TypeProperty(
        description: "Name of the person to say hello to.",
        flags: ObjectTypePropertyFlags.Identifier | ObjectTypePropertyFlags.Required)]
    public required string Name { get; set; }
}

[ResourceType("SayHelloTo")]
public class SayHelloTo : SayHelloToIdentifiers
{
    [TypeProperty("The text output 'Say Hello' message.", ObjectTypePropertyFlags.ReadOnly)]
    public string? OutputMessage { get; set; }
}