using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class Admin : AggregateRoot
    {
        public string Password { get; private set; } = string.Empty; //den skal hashes til databasen!

        private Admin()
        {

        }

        public static Admin Create()
        {
            return new Admin();
        }
    }
}
