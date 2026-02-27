using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowDomain.Domain.Entity
{
    public class User:IdentityUser
    {
        public ICollection<Order> Orders { get; set; } 
        public ICollection<Cart> Carts { get; set; }        
    }
}
