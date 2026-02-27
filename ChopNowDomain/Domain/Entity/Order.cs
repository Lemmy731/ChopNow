using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowDomain.Domain.Entity
{
    public class Order: BaseEntity
    {
        public string UserId { get; set; }
        public string Status { get; set; }  
        //to get all the carts that have this cartreferenceid and the login userid
       // public string CartReferenceId { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public DateTime DateUpdated { get; set; } = DateTime.Now;
        [Column (TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }    
    }
}
