using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CoreWebApi.Controllers;

[ApiController]
[Route("dev")]
public class DevTokenController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly IWebHostEnvironment _env;

    public DevTokenController(IConfiguration config, IWebHostEnvironment env)
    {
        _config = config;
        _env    = env;
    }

    /// <summary>
    /// Development only — generate a signed JWT with the requested scopes.
    /// Available scopes: blog.read, blog.write, blog.delete, blog.moderate
    /// </summary>
    /// <param name="scopes">Comma-separated list of scopes, e.g. blog.read,blog.write</param>
    [HttpGet("token")]
    public IActionResult GetToken([FromQuery] string scopes = "blog.read")
    {
        if (!_env.IsDevelopment())
            return NotFound();

        var signingKey = _config["Jwt:SigningKey"];
        if (string.IsNullOrEmpty(signingKey))
            return BadRequest("Jwt:SigningKey is not configured.");

        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new("sub",  "dev-user"),
            new("name", "Dev User")
        };

        foreach (var scope in scopes.Split(',', StringSplitOptions.RemoveEmptyEntries))
            claims.Add(new Claim("scope", scope.Trim()));

        var token = new JwtSecurityToken(
            issuer:             _config["Jwt:Issuer"] ?? "blog-api-dev",
            audience:           _config["Jwt:Audience"],
            claims:             claims,
            expires:            DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
    }
}
