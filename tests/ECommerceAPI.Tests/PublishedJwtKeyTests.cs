using System.Security.Cryptography;
using ECommerceAPI.Configuration;
using Xunit;

namespace ECommerceAPI.Tests;

// The key that was published must never appear here. Only its SHA-256 hash is known to the code, so
// these tests prove the two halves: a key whose hash is listed is rejected, and the app lists the right hash.
public class PublishedJwtKeyTests
{
    private static JwtOptions Options(string key) => new() { Key = key, Issuer = "issuer", Audience = "audience" };

    [Fact]
    public void Key_whose_hash_is_revoked_is_rejected_even_though_it_is_otherwise_valid()
    {
        var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        Assert.True(new JwtOptionsValidator().Validate(null, Options(key)).Succeeded);

        var result = new JwtOptionsValidator(JwtOptionsValidator.HashKey(key)).Validate(null, Options(key));

        Assert.True(result.Failed);
        Assert.Contains("published in Git", Assert.Single(result.Failures!));
        Assert.DoesNotContain(key, result.FailureMessage);
    }

    // If this fails, someone changed the hash and the published key could be accepted again.
    [Fact]
    public void Validator_lists_the_hash_of_the_published_key() =>
        Assert.Equal(
            "A6BC1E45B2F51E51B1615912A528A5D011BBA259F6301649ECA7ADFD15421C86",
            JwtOptionsValidator.PublishedKeyHash);

    [Fact]
    public void Hash_is_the_standard_sha256_of_the_utf8_key() =>
        Assert.Equal("BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD", JwtOptionsValidator.HashKey("abc"));
}
