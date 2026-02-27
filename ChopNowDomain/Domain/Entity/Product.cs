using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowDomain.Domain.Entity
{
    public class Product: BaseEntity
    {
        public string Name { get; set; }
        [Column(TypeName ="decimal(18, 2)")]
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int TotalQuantity { get; set; }  
        public string ImageUrl { get; set; }
        public bool InStock { get; set; }   
        public ICollection<Cart> Carts { get; set; }    
    }
}
