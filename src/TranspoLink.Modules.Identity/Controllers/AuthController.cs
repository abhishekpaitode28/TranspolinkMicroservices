using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Identity.Application.DTOs;
using TranspoLink.Modules.Identity.Application.Interfaces;
using TranspoLink.Modules.Identity.Domain.Entities;

namespace TranspoLink.Modules.Identity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _jwtService;
        private readonly IdentityDbContext _context;
        public AuthController(UserManager<ApplicationUser> userManager,IJwtTokenService jwtService,IdentityDbContext context)
        {
            this._userManager=userManager;
            this._jwtService=jwtService;
            this._context=context;
        }

        //[HttpPost("Regsiter")]

        //public async Task<IActionResult> Register(RegisterDto dto)
        //{


        //}
    }
}
