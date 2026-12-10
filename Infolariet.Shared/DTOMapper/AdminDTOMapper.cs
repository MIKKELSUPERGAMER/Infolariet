using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTOMapper
{
    public class AdminDTOMapper
    {
        // JWT (se bugs.md B6): DTO'en har kun ID og brugernavn. En Admin oprettes med
        // Admin.Create(username, passwordHash) i API'en, fordi hashen laves dér.
        public static AdminDTO ToAdminDTO(Admin admin)
        {
            return new AdminDTO(
                admin.ID,
                admin.Username
            );
        }
    }
}
