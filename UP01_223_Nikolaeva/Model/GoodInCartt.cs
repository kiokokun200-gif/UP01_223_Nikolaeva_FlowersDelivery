using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP01_223_Nikolaeva.Model
{
    public partial class GoodInCart
    {
        public decimal TotalItemPrice
        {
            get { return Quantity * Good.Price; }
        }

        public int AvailableQuantity
        {
            get
            {
                if (UserData.SelectedAddress == null)
                    return int.MaxValue;

                var stock = Core.context.GoodAvailableAddress
                    .FirstOrDefault(a => a.AddressID == UserData.SelectedAddress.ID && a.GoodID == GoodID);

                return stock != null ? stock.Quantity : 0;
            }
        }

    }
}
