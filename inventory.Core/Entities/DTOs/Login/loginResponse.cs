using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Core.Entities.DTOs.Login
{
    public class loginResponse
    {
        public bool response { get; set; }
        public string? token { get; set; }
        public DateTime? expiration { get; set; }
        public string? username { get; set; }
    }
}
