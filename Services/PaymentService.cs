using Microsoft.EntityFrameworkCore;
using SakilaMvc.Data;
using SakilaMvc.Models.Dto;
using System.Reflection.Metadata.Ecma335;

namespace SakilaMvc.Services
{
    public class PaymentService
    {
        private readonly SakilaDbContext _context;
        public PaymentService(SakilaDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// 计算每个月收入的累计值
        /// </summary>
        /// <returns></returns>
        public async Task<List<PaymentDto>> QueryIncomeByMonth()
        {
            return await _context.Payments
                .GroupBy(p => p.PaymentDate.Date)
                .Select(p => new PaymentDto
                {
                    DateStr = p.Key.ToString("yyyy/MM/dd"),
                    Amount = p.Select(x => x.Amount).Sum()
                })
                .ToListAsync();
        }
    }
}
