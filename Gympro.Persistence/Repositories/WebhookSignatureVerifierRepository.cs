using Gympro.Application.Contract.Persistence;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;
namespace Gympro.Persistence.Repositories;

public class WebhookSignatureVerifierRepository : IWebhookSignatureVerifierRepository
{
    private readonly byte[] _key;

    public WebhookSignatureVerifierRepository(IConfiguration config)
        => _key = Encoding.UTF8.GetBytes(config["Payment:WebhookSecret"]!);

    public bool IsValid(string rawBody, string? signature)
    {
        if (string.IsNullOrEmpty(signature)) return false;

        var hash = HMACSHA256.HashData(_key, Encoding.UTF8.GetBytes(rawBody));
        var expected = Convert.ToHexString(hash).ToLowerInvariant();

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expected),
            Encoding.UTF8.GetBytes(signature.ToLowerInvariant()));
    }
}
