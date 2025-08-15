using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_BLL.DTOs
{
    public class UserDTO
    {

        [Required]
        public string Username { get; set; }

        [Required]
        public string Email { get; set; }
     
        public string? PhoneNumber { get; set; }

        //public string token { get; set; }

        //public List<string> Roles { get; set; }

        //public DateTime Expiration { get; set; }


    }
}
