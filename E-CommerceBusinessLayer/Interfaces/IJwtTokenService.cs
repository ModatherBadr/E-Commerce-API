using E_CommerceDataAccessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_CommerceBusinessLayer.Interfaces
{
    public interface IJwtTokenService
    {
        string GenerateToken(UserDTO user);
    }
}
