using Infra.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositorty
{
    public class BcryptPasswordHasher : IPasswordHasher
    {
        public string Hash(string p)
        {
            return BCrypt.Net.BCrypt.HashPassword(p);
        }

        public bool Verify(string inputPassword, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(inputPassword, hashedPassword);
        }
    }
}