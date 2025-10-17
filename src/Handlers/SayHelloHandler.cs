using Bicep.Local.Extension.Host.Handlers;
using SayHelloExtension.Models;

namespace SayHelloExtension.Handlers;

public class SayHelloHandler : TypedResourceHandler<SayHelloTo, SayHelloToIdentifiers>
{
    // protected override async Task<ResourceResponse> Preview(ResourceRequest request, CancellationToken cancellationToken)
    // {
    //     await Task.CompletedTask;
    //     // For preview, compute what the output would be without side effects.
    //     request.Properties.OutputMessage = $"Hello, {request.Properties.Name}";
    //     return GetResponse(request);
    // }

    protected override async Task<ResourceResponse> CreateOrUpdate(ResourceRequest request, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
        request.Properties.OutputMessage = $"Hello, {request.Properties.Name}";
        return GetResponse(request);
    }

    protected override SayHelloToIdentifiers GetIdentifiers(SayHelloTo properties)
        => new()
        {
            Name = properties.Name,
        };
}

