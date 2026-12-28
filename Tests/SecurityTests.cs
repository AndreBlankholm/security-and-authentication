using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text.Encodings.Web;

namespace security_and_authentication.Tests;

[TestClass]
public sealed class SecurityTests
{
    private static WebApplicationFactory<Program> _factory = null!;
    private static HttpClient _client = null!;

    [ClassInitialize]
    public static void Initialize(TestContext _)
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                    options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                    options.DefaultForbidScheme = TestAuthHandler.SchemeName;
                }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthHandler.SchemeName,
                    _ => { });
            }));

        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost")
        });
    }

    [ClassCleanup]
    public static void Cleanup()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public void RegistrationRejectsSqlInjectionShapedEmail()
    {
        var model = new RegisterViewModel
        {
            Email = "' OR 1=1 --",
            Password = "SecurePass1!",
            ConfirmPassword = "SecurePass1!"
        };

        var errors = Validate(model);

        Assert.IsTrue(errors.Any(error => error.MemberNames.Contains(nameof(model.Email))));
    }

    [TestMethod]
    public void RegistrationRejectsPasswordMismatchAndOversizedInput()
    {
        var mismatch = new RegisterViewModel
        {
            Email = "user@example.test",
            Password = "SecurePass1!",
            ConfirmPassword = "DifferentPass1!"
        };
        var oversized = new RegisterViewModel
        {
            Email = "user@example.test",
            Password = new string('A', 129),
            ConfirmPassword = new string('A', 129)
        };

        Assert.IsTrue(Validate(mismatch).Any(error =>
            error.MemberNames.Contains(nameof(mismatch.ConfirmPassword))));
        Assert.IsTrue(Validate(oversized).Any(error =>
            error.MemberNames.Contains(nameof(oversized.Password))));
    }

    [TestMethod]
    public async Task AdminDashboardRequiresAdminRole()
    {
        var anonymousResponse = await _client.GetAsync("/Admin/Dashboard");
        Assert.AreEqual(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);

        using var userRequest = CreateRoleRequest("User");
        var userResponse = await _client.SendAsync(userRequest);
        Assert.AreEqual(HttpStatusCode.Forbidden, userResponse.StatusCode);

        using var adminRequest = CreateRoleRequest("Admin");
        var adminResponse = await _client.SendAsync(adminRequest);
        Assert.AreEqual(HttpStatusCode.OK, adminResponse.StatusCode);
        StringAssert.Contains(await adminResponse.Content.ReadAsStringAsync(), "Admin Dashboard");
    }

    [TestMethod]
    public async Task RegistrationRejectsPostWithoutAntiforgeryToken()
    {
        using var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Email"] = "user@example.test",
            ["Password"] = "SecurePass1!",
            ["ConfirmPassword"] = "SecurePass1!"
        });

        var response = await _client.PostAsync("/Account/Register", content);

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static HttpRequestMessage CreateRoleRequest(string role)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/Admin/Dashboard");
        request.Headers.Add(TestAuthHandler.RoleHeaderName, role);
        return request;
    }

    private static List<ValidationResult> Validate(object model)
    {
        var errors = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), errors, validateAllProperties: true);
        return errors;
    }
}

internal sealed class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "SecurityTest";
    public const string RoleHeaderName = "X-Test-Role";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var role = Request.Headers[RoleHeaderName].ToString();
        if (string.IsNullOrWhiteSpace(role))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "security-test-user"),
            new Claim(ClaimTypes.Name, "security-test-user"),
            new Claim(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
