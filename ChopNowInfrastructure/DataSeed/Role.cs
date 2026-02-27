using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowInfrastructure.DataSeed
{
    public class Role:IdentityRole
    {
        public bool AllowedForFoundation { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public DateTime? DateUpdated { get; set; }
        public bool IsDeprecated { get; set; }
    }
}
