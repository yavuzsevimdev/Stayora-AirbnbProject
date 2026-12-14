using MYAcademy_AirbnbProject.Dtos.AppUserDtos;

namespace MYAcademy_AirbnbProject.Models
{
    public class CustomerManagementViewModel
    {
        public List<CustomerManagementDto> Customers { get; set; } = new();

        public int TotalCustomers { get; set; }

        public int ActiveCustomers { get; set; }

        public int InactiveCustomers { get; set; }

        public int VipCustomers { get; set; }

        public decimal TotalCustomerSpending { get; set; }
    }
}