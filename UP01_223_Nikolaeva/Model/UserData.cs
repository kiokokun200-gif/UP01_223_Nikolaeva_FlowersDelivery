using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP01_223_Nikolaeva.Model
{
    public static class UserData
    {
        public static User CurrentUser { get; set; } = Core.context.User.First(s => s.RoleID == 1);

        public static AvailabilityAddress SelectedAddress { get; set; }

        public static DeliveryAddress DeliveryAddress { get; set; }

        public static string FullAddressDisplay
        {
            get
            {
                if (SelectedAddress == null)
                    return "Выберите адрес";

                return $"{SelectedAddress.City}, {SelectedAddress.Street}, {SelectedAddress.House}";

                

            }
        }
    }
}
