using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using API.Dtos;
using API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    public class AccountController(AppDbContext context) : BaseApiController
    {
        [HttpPost("register")] //api/account/register
        public async Task<ActionResult<AppUser>> Register(RegisterDto registerdto)
        {

            if (await EmailExists(registerdto.Email)) return BadRequest("Email Taken");

            using var hmac = new HMACSHA512();
            var user = new AppUser
            {
                DisplayName = registerdto.DisplayName,
                Email = registerdto.Email,
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(registerdto.Password)),
                PasswordSalt = hmac.Key
            };

            context.Users.Add(user); // Tell entity framework to track changes on User
            await context.SaveChangesAsync(); // Save changes that has been tracked on User

            return user;
        }

        private async Task<bool> EmailExists(String email)
        {
            return await context.Users.AnyAsync(x => x.Email.ToLower() == email.ToLower());
        }
    }
}