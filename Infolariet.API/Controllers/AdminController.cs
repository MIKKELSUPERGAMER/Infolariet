using Infolariet.Infrastructure.IRepository;
using Infolariet.Infrastructure.Repository;
using Infolariet.Shared.DTO;
using Infolariet.Shared.DTOMapper;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Infolariet.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : Controller
    {
        private readonly IAdminRepository _adminRepository;
        public AdminController(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }
        //lader denne api controller forblive tom indtil videre.
    }
}
