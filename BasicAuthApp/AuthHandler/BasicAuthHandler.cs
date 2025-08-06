using BasicAuthApp.Models;
using BasicAuthApp.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers; // AuthorizationHeaderValue comes from here
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace BasicAuthApp.AuthHandler
{
    public class BasicAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private readonly IUserRepository _userRepository;
        public BasicAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, IUserRepository userRepository) : base(options, logger, encoder)
        {
            _userRepository=userRepository;
        }

       
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
            {
                return AuthenticateResult.Fail("Missing Authorization Header");
            }

            User? user;

            try
            {
                if (!AuthenticationHeaderValue.TryParse(Request.Headers["Authorization"], out var authHeader))
                {
                    return AuthenticateResult.Fail("Invalid Authorization Header Format");
                }
                var credentialBytes = Convert.FromBase64String(authHeader.Parameter ?? string.Empty);

                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);

                if (credentials.Length != 2)
                {
                    return AuthenticateResult.Fail("Invalid Authorization Header Content");
                }

                var userName = credentials[0];
                var password = credentials[1];

                user = await _userRepository.ValidateUser(userName, password);
            }
            catch (FormatException)
            {
                return AuthenticateResult.Fail("Invalid Base64 Encoding in Authorization Header");
            }
            catch(Exception ex)
            {
                return AuthenticateResult.Fail($"Error Processing Authorization Header {ex.Message}");
            }

            if (user == null)
            {
                return AuthenticateResult.Fail("Invalid UserName or Password");
            }

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()), // A single piece of user info (ID, name, role)
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.Role,(user.UserName=="admin"?"Admin":"User"))
            };

            var identity = new ClaimsIdentity(claims,Scheme.Name); // A user's identity and how they were authenticated

            var principal = new ClaimsPrincipal(identity); // The authenticated user

            var ticket = new AuthenticationTicket(principal,Scheme.Name); // register the authenticated user
            Response.Headers.Add("X-AUTH", "Basic Authentication is successed");
            return AuthenticateResult.Success(ticket); // ticket tells who the user is and how it is authenticated.

        }

        protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.Headers["WWW-Authenticate"] = "Basic realm=\"BasicAuthApp\",charset=\"UTF-8\"";

            Response.StatusCode=StatusCodes.Status401Unauthorized;
            Response.Headers.Add("X-AUTH", "Basic Authentication is failed");
            await Response.WriteAsync("You need to authenticate to access this resource.");


        }
    }
}
