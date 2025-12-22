using Microsoft.AspNetCore.Mvc;
using SakilaMvc.Models.Dto;
using SakilaMvc.Services;

namespace SakilaMvc.Api
{
    [ApiController]
    [Route("Payment")]
    [Produces(contentType: "application/json")]
    public class PaymentController : Controller
    {
        private readonly PaymentService _paymentService;
        public PaymentController(PaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet("QueryIncomeByMonth")]
        public Task<List<PaymentDto>> QueryIncomeByMonth()
        {
            return _paymentService.QueryIncomeByMonth();
        }
    }
}
