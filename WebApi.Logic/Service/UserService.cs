using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using System.Text;
using WebApi.Data.Models;
using WebApi.Data.Repositories;
using WebApi.Shared.DTO;
using WebApi.Shared.Exceptions;

namespace WebApi.Logic.Service;

public class UserService(
    UserRepository userRepository,
    IMapper mapper,
    IConfiguration config,
    IHttpContextAccessor httpContextAccessor )
{
    public async Task<UserReadDto> CreateUserAsync(UserCreateDto userCreateDto)
    {

        //  Username yoki password bo‘sh yoki faqat probel bo‘lsa — darhol xato qaytaramiz
        userCreateDto.UserName = userCreateDto.UserName.Trim().ToLower();

        // Username bandligini tekshirish
        if (await userRepository.GetByUserNameAsync(userCreateDto.UserName) != null)
            throw new BadRequestException("Username is already taken");

        var user = mapper.Map<User>(userCreateDto);
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, userCreateDto.Password);

        await userRepository.CreateAsync(user);

        return mapper.Map<UserReadDto>(user);
    }

    public async Task<UserReadDto> GetProfileAsync()
    {
        var userPrincipal = httpContextAccessor.HttpContext?.User;
        var username = userPrincipal?.FindFirstValue(ClaimTypes.Name) ?? "";
        
        var user = await userRepository.GetByUserNameAsync(username);

        if (user == null)
            throw new NotFoundException("User not found");

        return mapper.Map<UserReadDto>(user);
    }

    public async Task<TokenDto> LoginAsync(UserLoginDto userLoginDto)
    {
        // 2. Foydalanuvchini username orqali bazadan izlaymiz
        var user = await userRepository.GetByUserNameAsync(userLoginDto.UserName);

        // Agar topilmasa — noto‘g‘ri login/parol xatosi qaytadi
        if (user == null)
            throw new AuthenticationException("Incorrect Username or Password");

        // 3. Kiritilgan parolni bazadagi hash bilan solishtiramiz
        var result = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, userLoginDto.Password);

        // Agar parol noto‘g‘ri bo‘lsa — ham xato
        if (result == PasswordVerificationResult.Failed)
            throw new AuthenticationException("Incorrect Username or Password");

        // 4. JWT token ichiga yoziladigan claim’lar (foydalanuvchi haqida ma’lumotlar)
        var claims = new List<Claim>
    {
        // foydalanuvchi ID
        new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        // to‘liq ism (null bo‘lsa — bo‘sh string)
        new(JwtRegisteredClaimNames.Name, user.FullName ?? ""),
        // login (username)
        new(JwtRegisteredClaimNames.UniqueName, user.UserName),
        // token uchun unikal identifikator
        new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

        // 5. JWT Secret Key’ni konfiguratsiyadan olish
        var jwtKey = config.GetValue<string>("JWT_SecretKey");

        // Agar kalit konfiguratsiyada yo‘q bo‘lsa — xato
        if (string.IsNullOrEmpty(jwtKey))
            throw new Exception("JWT Secret Key is not configured");

        // 6. Secret kalitni baytlarga aylantiramiz
        var secretKey = Encoding.UTF8.GetBytes(jwtKey);

        // 7. SymmetricSecurityKey obyekti yasaymiz (HMAC algoritm uchun)
        var symmetricKey = new SymmetricSecurityKey(secretKey);

        // 8. Tokenni yasaymiz
        var token = new JwtSecurityToken(
            claims: claims,                         // foydalanuvchi claimlari
            expires: DateTime.UtcNow.AddDays(7),    // token muddati — 7 kun
            signingCredentials: new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256) // imzolash usuli
        );

        // 9. Tokenni string ko‘rinishiga o‘tkazib DTO qaytaramiz
        return new TokenDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token)
        };
    }
}
