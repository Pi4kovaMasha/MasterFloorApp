using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterFloorApp.Models
{
    public class OrderViewModel
    {
        public int PartnerID { get; set; }
        public string PartnerName { get; set; }
        public System.DateTime OrderDate { get; set; }
        public int StatusID { get; set; }
        public string StatusName { get; set; }
        public System.Collections.Generic.List<PartnerProducts> ProductsInOrder { get; set; }

        public int DiscountPercent { get; set; }
        public bool HasDiscount { get { return DiscountPercent > 0; } }

        public decimal TotalCost
        {
            get
            {
                decimal sum = ProductsInOrder?.Sum(p => p.Quantity * p.Products.MinCost) ?? 0;

                if (DiscountPercent > 0)
                {
                    return sum * (100 - DiscountPercent) / 100;
                }

                return sum;
            }
        }
    }
}
