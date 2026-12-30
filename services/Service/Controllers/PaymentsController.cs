using Microsoft.AspNetCore.Mvc;
using BusinessLogic;

namespace Controller
{
    public class PaymentController: ControllerBase
    {
        private readonly PaymentsBusinessLogic _paymentsBusinessLogic;
        public PaymentController(PaymentsBusinessLogic paymentsBusinessLogic)
        {
            _paymentsBusinessLogic = paymentsBusinessLogic;
        }

        [HttpPost("process-payment")]
        public async Task processPayment()
        {
            
        }
        
    }
}