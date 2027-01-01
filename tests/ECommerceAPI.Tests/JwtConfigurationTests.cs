using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using ECommerceAPI.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace ECommerceAPI.Tests;

// None of these tests reach the database: DELETE /api/product/0 is an admin-only
// endpoint that rejects the ID before it runs a query.
public class JwtConfigurationTests
{
    private static string NewKey() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    // "Testing" loads neither appsettings.Development.json nor the developer's user secrets.
    private static WebApplicationFactory<Program> App(
        string? key, string? issuer = null, string? audience = null,
        string connection = "Server=unused") =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseEnvironment("Testing");
            b.UseSetting("ConnectionStrings:DefaultConnection", connection);
            if (key != null) b.UseSetting("Jwt:Key", key);
            if (issuer != null) b.UseSetting("Jwt:Issuer", issuer);
            if (audience != null) b.UseSetting("Jwt:Audience", audience);
        });

    private static string Token(string key, string role = "Admin", string algorithm = SecurityAlgorithms.HmacSha256) =>
        new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            issuer: "ECommerceAPI",
            audience: "ECommerceClient",
            claims: [new Claim(ClaimTypes.NameIdentifier, "1"), new Claim(ClaimTypes.Role, role)],
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), algorithm)));

    private static async Task<HttpStatusCode> CallAdminEndpoint(string appKey, string? token)
    {
        using var app = App(appKey);
        using var client = app.CreateClient();
        if (token != null) client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return (await client.DeleteAsync("/api/product/0")).StatusCode;
    }

    [Theory]
    [InlineData(null, "missing")]
    [InlineData("   ", "missing")]
    [InlineData("only-31-bytes-long-key-12345678", "too short")]
    public void App_does_not_start_with_a_missing_or_weak_key(string? key, string expected)
    {
        using var app = App(key);

        var error = Assert.Throws<OptionsValidationException>(() => app.CreateClient());

        Assert.Contains(expected, error.Message);
        if (!string.IsNullOrWhiteSpace(key)) Assert.DoesNotContain(key, error.Message);
    }

    [Fact]
    public void App_does_not_start_without_an_issuer()
    {
        using var app = App(NewKey(), issuer: " ");
        Assert.Contains("Jwt:Issuer", Assert.Throws<OptionsValidationException>(() => app.CreateClient()).Message);
    }

    [Fact]
    public void App_does_not_start_without_an_audience()
    {
        using var app = App(NewKey(), audience: " ");
        Assert.Contains("Jwt:Audience", Assert.Throws<OptionsValidationException>(() => app.CreateClient()).Message);
    }

    [Fact]
    public void App_does_not_start_without_a_connection_string()
    {
        using var app = App(NewKey(), connection: "");
        Assert.Contains("DefaultConnection", Assert.Throws<InvalidOperationException>(() => app.CreateClient()).Message);
    }

    [Fact]
    public async Task Token_signed_with_the_configured_key_is_accepted()
    {
        var key = NewKey();
        Assert.Equal(HttpStatusCode.BadRequest, await CallAdminEndpoint(key, Token(key)));
    }

    [Fact]
    public async Task Token_signed_with_another_key_is_rejected() =>
        Assert.Equal(HttpStatusCode.Unauthorized, await CallAdminEndpoint(NewKey(), Token(NewKey())));

    [Fact]
    public async Task Token_signed_with_another_algorithm_is_rejected()
    {
        var key = NewKey();
        Assert.Equal(HttpStatusCode.Unauthorized,
            await CallAdminEndpoint(key, Token(key, algorithm: SecurityAlgorithms.HmacSha512)));
    }

    [Fact]
    public async Task Request_without_a_token_is_rejected() =>
        Assert.Equal(HttpStatusCode.Unauthorized, await CallAdminEndpoint(NewKey(), null));

    [Fact]
    public async Task Customer_cannot_call_an_admin_endpoint()
    {
        var key = NewKey();
        Assert.Equal(HttpStatusCode.Forbidden, await CallAdminEndpoint(key, Token(key, role: "Customer")));
    }
}
