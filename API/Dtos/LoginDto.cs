using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Dtos
{
    public class LoginDto
    {
        public String Email { get; set; } = "";
        public String Password { get; set; } = "";
    }
}