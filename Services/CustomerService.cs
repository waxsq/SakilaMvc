using Microsoft.EntityFrameworkCore;
using SakilaMvc.Data;
using SakilaMvc.Models.Dto;

namespace SakilaMvc.Services
{
    public class CustomerService
    {
        private readonly SakilaDbContext _context;
        public CustomerService(SakilaDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 查询所有客户的完整信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<CustomerDto>> QueryAllCustomerInfo()
        {
            var result = from c in _context.Customers
                         join a in _context.Addresses on c.AddressId equals a.AddressId
                         join ci in _context.Cities on a.CityId equals ci.CityId
                         select new CustomerDto
                         {
                             CustomerName = String.Concat(c.FirstName, c.LastName),
                             Address = String.Concat(a.Address1, a.Address2),
                             City = ci.City1
                         };
            
            return await result.ToListAsync();
        }


        /// <summary>
        /// 查询所有客户的完整信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<CustomerDto>> QueryAllCustomerInfoLambda()
        {
            return await _context.Customers
                .Select(a => new CustomerDto
                {
                    CustomerName = string.Concat(a.FirstName,a.LastName),
                    Address = string.Concat(a.Address.Address1,a.Address.Address2),
                    City = a.Address.City.City1
                })
                .ToListAsync();
        }
    }
}
