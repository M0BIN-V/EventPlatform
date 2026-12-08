using Files.Application.Common.Contracts.Services;
using Files.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace Files.Infrastructure.Services;

public sealed class ConfigurationOwnerService : IOwnerService
{
    private readonly Dictionary<string, Owner> _owners;

    public ConfigurationOwnerService(IConfiguration configuration)
    {
        var owners = configuration.GetSection("Files:Owners").Get<List<Owner>>()
                     ?? throw new InvalidOperationException("Configuration section 'Files:Owners' is missing.");

        _owners = owners.ToDictionary(owner => owner.Type, StringComparer.OrdinalIgnoreCase);
    }

    public IEnumerable<Owner> GetOwners() => _owners.Values;

    public Owner? GetOwner(string ownerType) => _owners.GetValueOrDefault(ownerType);
}
