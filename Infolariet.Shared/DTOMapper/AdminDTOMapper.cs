using Infolariet.Domain.Entity;
using Infolariet.Shared.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infolariet.Shared.DTOMapper
{
    public class AdminDTOMapper
    {
        public static AdminDTO ToAdminDTO(Admin admin)
        {
            return new AdminDTO(
                admin.ID,
                admin.Password
            );
        }

        public static Admin DTOToAdmin(AdminDTO adminDTO)
        {
            return Admin.Create();
        }
    }
}
