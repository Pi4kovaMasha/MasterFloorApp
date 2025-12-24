using System.Linq;

namespace MasterFloorApp
{
    public partial class Partners
    {
        public int Discount
        {
            get
            {
                long totalCount = this.PartnerProducts.Sum(p => p.Quantity);

                if (totalCount > 300000) return 15;
                if (totalCount > 50000) return 10;
                if (totalCount > 10000) return 5;
                return 0;
            }
        }

        public decimal TotalOrdersCost
        {
            get
            {
                if (this.PartnerProducts == null || this.PartnerProducts.Count == 0)
                    return 0;

                return this.PartnerProducts.Sum(p => p.Quantity * p.Products.MinCost);
            }
        }
    }
}