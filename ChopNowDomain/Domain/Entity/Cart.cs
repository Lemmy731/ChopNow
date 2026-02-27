using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChopNowDomain.Domain.Entity
{
    public class Cart: BaseEntity
    {
        public string ProductId { get; set; }
        public Product Product { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public int Quantity { get; set; }
        public int CompareQuantity { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [Column (TypeName ="decimal(18,2)")]
        public decimal TotalAmount { get; set; }    
        public string Status { get; set; } //initially active when cart is added to order it becomes inactive
        public string ProductName { get; set; }    
        //public string CartReferenceId { get; set; }  
        public DateTime CreatedDate { get; set; } = DateTime.Now; 
        //if updated date change it means the user made order if 
        //updated date is the same with created date the user did 
        //not make an order
        public DateTime UpdatedDate { get; set; } = DateTime.Now;
    }
}
