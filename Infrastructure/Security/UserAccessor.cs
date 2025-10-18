using Application.Abstraction;
using Microsoft.AspNetCore.Http;
using Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Security
{
    public class UserAccessor : IUserAccessor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly DataContext _context;

        public UserAccessor(IHttpContextAccessor httpContextAccessor, DataContext context)
        {
            _httpContextAccessor = httpContextAccessor;
            _context = context;
        }

        public string GetUserId()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst("id").Value;
        }

        public string GetUserEmail() {
            return _httpContextAccessor.HttpContext.User.FindFirst("email").Value;
        }
    }
}
