using BankingSystemCore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using BankingSystemCore.Application.DTOs;

namespace BankingSystemCore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        /// <summary>
        /// Creates a payment transaction
        /// </summary>
        [HttpPost("payment")]
        public async Task<IActionResult> CreatePayment([FromBody] PaymentRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request.");

            var result = await _transactionService.ProcessPaymentAsync(request);

            return Ok(result);
        }

        /// <summary>
        /// Get transaction by Id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTransactionById(Guid id)
        {
            var transaction = await _transactionService.GetTransactionByIdAsync(id);

            if (transaction == null)
                return NotFound();

            return Ok(transaction);
        }
    }
}