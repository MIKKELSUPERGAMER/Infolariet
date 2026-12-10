using System;

namespace Infolariet.Domain.Entity
{
    public class Admin : AggregateRoot
    {
        // JWT (se bugs.md B6): brugernavn + HASH af koden. Selve koden gemmes aldrig.
        // Hashen laves og tjekkes i API'en (PasswordHasher), så Domain ikke skal kende til kryptering.
        public string Username { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;

        private Admin()
        {

        }

        public static Admin Create(string username, string passwordHash)
        {
            return new Admin { Username = username, PasswordHash = passwordHash };
        }

        public void ChangePassword(string passwordHash)
        {
            PasswordHash = passwordHash;
        }
    }
}
