using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ECommerceAPI.Configuration
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Key { get; set; } = "";
        public string Issuer { get; set; } = "";
        public string Audience { get; set; } = "";

        public SymmetricSecurityKey CreateSigningKey() => new(Encoding.UTF8.GetBytes(Key));
    }

    // Runs at startup, so a bad configuration stops the app instead of failing on the first login.
    // Messages must never include the key itself.
    public class JwtOptionsValidator : IValidateOptions<JwtOptions>
    {
        // HMAC-SHA256 needs a key at least as long as its 256-bit output.
        private const int MinimumKeyBytes = 32;

        // SHA-256 of the key that was published in this repository's Git history.
        // The key is compromised forever, so refuse it if someone copies it back.
        private const string PublishedKeyHash =
            "A6BC1E45B2F51E51B1615912A528A5D011BBA259F6301649ECA7ADFD15421C86";

        public ValidateOptionsResult Validate(string? name, JwtOptions options)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(options.Key))
            {
                errors.Add("Jwt:Key is missing. In development run 'dotnet user-secrets set \"Jwt:Key\" <value>'; " +
                           "elsewhere set the environment variable Jwt__Key.");
            }
            else
            {
                var keyBytes = Encoding.UTF8.GetBytes(options.Key);
                if (keyBytes.Length < MinimumKeyBytes)
                    errors.Add($"Jwt:Key is too short. Use at least {MinimumKeyBytes} random bytes.");
                if (Convert.ToHexString(SHA256.HashData(keyBytes)) == PublishedKeyHash)
                    errors.Add("Jwt:Key is the old key that was published in Git. Generate a new one.");
            }

            if (string.IsNullOrWhiteSpace(options.Issuer))
                errors.Add("Jwt:Issuer is missing.");
            if (string.IsNullOrWhiteSpace(options.Audience))
                errors.Add("Jwt:Audience is missing.");

            return errors.Count > 0
                ? ValidateOptionsResult.Fail(errors)
                : ValidateOptionsResult.Success;
        }
    }
}
