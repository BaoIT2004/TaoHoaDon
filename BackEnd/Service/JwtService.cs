

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BackEnd.Models;
using BackEnd.Repositories;
using Microsoft.IdentityModel.Tokens;
using WebApplication1.DTOs.Auth;

namespace BackEnd.Service;

public class JwtService
{
    private readonly IConfiguration _config; // cho phep doc tu appsettings.json.
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    private readonly UserRepository _userRepository;
    public JwtService(IConfiguration config, IRefreshTokenRepository refreshTokenRepository, UserRepository userRepository)
    {
        _config = config;
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
    }

    public static String HashRefreshToken(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    public async Task<string> GenerateRefreshToken(int userId)
    {
        var refreshTokenValidityDays = _config.GetValue<int>("Jwt:RefreshTokenDays");
        var tokenValue = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var refreshToken = new RefreshToken
        {
            TokenHash = HashRefreshToken(tokenValue),
            Expiry = DateTime.UtcNow.AddDays(refreshTokenValidityDays),
            UserId = userId
        };

        await _refreshTokenRepository.Create(refreshToken);
        return tokenValue;
    }


    public async Task<TokenResponseDto> GenerateToken(User user)
    {
        //1.Tạo thông tin người dùng
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        //2.Tạo chìa khóa
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        //3.Tạo chữ ký
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        //Tạo Jwt
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_config["Jwt:DurationInMinutes"])),
            signingCredentials: creds
        );

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);// chuyển đổi đối tượng JwtSecurityToken thành chuỗi JWT để gửi về cho Client.
        return new TokenResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = await GenerateRefreshToken(user.Id)
        };
    }

    public async Task<(User User, TokenResponseDto Token)?> ValidateToken(string Token)
    {
        var refreshTokenHash = HashRefreshToken(Token);
        var refreshToken = await _refreshTokenRepository.Get(refreshTokenHash);
        if (refreshToken is null || refreshToken.Expiry <= DateTime.UtcNow)
        {
            return null;
        }
        var user = await _userRepository.getUserById(refreshToken.UserId);
        if (user is null)
        {
            return null;
        }
        await _refreshTokenRepository.Delete(refreshToken);
        return (user, await GenerateToken(user));
    }
}