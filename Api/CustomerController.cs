using Microsoft.AspNetCore.Mvc;
using SakilaMvc.Models.Dto;
using SakilaMvc.Services;

namespace SakilaMvc.Api
{
    [ApiController]
    [Route("customer")]
    [Produces(contentType: "application/json")]
    public class CustomerController : Controller
    {
        private readonly CustomerService _customerService;
        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("QueryAllCustomerInfo")]
        public async Task<List<CustomerDto>> QueryAllCustomerInfo()
        {
            return await _customerService.QueryAllCustomerInfo();
        }


        [HttpGet("QueryAllCustomerInfoLambda")]
        public async Task<List<CustomerDto>> QueryAllCustomerInfoLambda()
        {
            return await _customerService.QueryAllCustomerInfoLambda();
        }
    }
}
