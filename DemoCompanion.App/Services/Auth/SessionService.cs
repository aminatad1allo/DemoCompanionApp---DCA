
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DemoCompanion.App.Services.Auth
{
    /// <summary>
    /// Handles user session state by storing and parsing JWT tokens.
    /// </summary>
    public class SessionService : ISessionService
    {
        /// <summary>
        /// Gets the current user's ID extracted from the JWT.
        /// </summary>
        public int? UserId { get; private set; }

        /// <summary>
        /// Gets the current user's role from the JWT.
        /// </summary>
        public string? UserRole { get; private set; }

        /// <summary>
        /// Gets the raw JWT token string.
        /// </summary>
        public string? JwtToken { get; private set; }


        /// <summary>
        /// Loads the JWT from secure storage and parses it to extract claims.
        /// </summary>
        public async Task LoadTokenDataAsync()
        {
            try
            {
                JwtToken = await SecureStorage.GetAsync("jwt");
                Console.WriteLine($" JWT uit SecureStorage: {(JwtToken ?? "null")}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Fout bij ophalen van JWT uit SecureStorage: {ex.Message}");
                return;
            }

            if (!string.IsNullOrEmpty(JwtToken))
            {
                Console.WriteLine(" JWT niet leeg, door naar parsen.");
                ParseJwtToken(JwtToken);
            }
            else
            {
                Console.WriteLine(" JWT is leeg of niet gevonden.");
            }
        }


        /// <summary>
        /// Saves a JWT token to secure storage and parses it.
        /// </summary>
        public async Task SetTokenAsync(string token)
        {
            JwtToken = token;
            await SecureStorage.SetAsync("jwt", token);
            ParseJwtToken(token);
        }


        /// <summary>
        /// Clears the session state and removes the JWT from storage.
        /// </summary>
        public void ClearSession()
        {
            UserId = null;
            UserRole = null;
            JwtToken = null;
            SecureStorage.Remove("jwt");
        }


        /// <summary>
        /// Parses a JWT token to extract the user ID and role claims.
        /// </summary>
        private void ParseJwtToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();

            if (!handler.CanReadToken(token))
            {
                Console.WriteLine("JWT kan niet gelezen worden.");
                return;
            }

            var jwt = handler.ReadJwtToken(token);

            
            foreach (var claim in jwt.Claims)
            {
                Console.WriteLine($" Type: {claim.Type}, Value: {claim.Value}");
            }

            var userIdClaim = jwt.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier || c.Type == JwtRegisteredClaimNames.Sub);
            var roleClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);

            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int parsedId))
            {
                UserId = parsedId;
                Console.WriteLine($" UserId succesvol geparsed: {parsedId}");
            }
            else
            {
                Console.WriteLine("Kan UserId niet parsen of UserId-claim is null.");
            }

            UserRole = roleClaim?.Value;
            Console.WriteLine($" UserRole: {UserRole ?? "geen rol gevonden"}");
        }

    }
}
