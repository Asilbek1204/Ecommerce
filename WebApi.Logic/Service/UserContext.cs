using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using WebApi.Logic.Interfaces;

namespace WebApi.Logic.Service
{
    public class UserContext : IUserContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int UserId => int.Parse(_httpContextAccessor.HttpContext.User
            .FindFirst(ClaimTypes.NameIdentifier).Value);

        public bool IsAdmin => _httpContextAccessor.HttpContext.User
            .IsInRole("Admin");
    }
}