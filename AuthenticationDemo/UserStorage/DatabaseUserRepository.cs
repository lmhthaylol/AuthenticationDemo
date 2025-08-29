using AuthenticationDemo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace UserStorage
{
    public class DatabaseUserRepository : IUserRepository
    {
        private readonly UserDb _context;

        public DatabaseUserRepository(UserDb context)
        {
            _context = context;
        }

        public async Task<User?> FindByUserNameAsync(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new ArgumentException("User name cannot be null or empty.", nameof(userName));
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
            return user;
        }

        public async Task SaveAsync(User user)
        {
            // Check if the user already exists in the database
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.UserName == user.UserName);

            if (existingUser == null)
            {
                _context.Users.Add(user);
            }
            else
            {
                throw new ArgumentException("User with this username already exists.");
            }

            await _context.SaveChangesAsync();
        }

        private static bool IsValidUserName(string userName)
        {
            return userName.All((c) => char.IsAsciiLetterOrDigit(c) || c == '-');
        }
    }
}
