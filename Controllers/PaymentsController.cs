using Microsoft.AspNetCore.Mvc;
using Payments.UseCases;
using Payments.UseCases.Interfaces;

namespace Payments.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PaymentsController(
        GetPaymentUseCase getPaymentUseCase,
        GetPaymentsUseCase getPaymentsUseCase,
        DeletePaymentUseCase deletePaymentUseCase,
        UpdatePaymentUseCase updatePaymentUseCase,
        CreatePaymentUseCase createPaymentUseCase
            ) : Controller
    {
        private readonly ILogger<PaymentsController> _logger;
        private readonly IGetPaymentUseCase _getPaymentUseCase = getPaymentUseCase;
        private readonly IGetPaymentsUseCase _getPaymentsUseCase = getPaymentsUseCase;
        private readonly IDeletePaymentUseCase _deletePaymentUseCase = deletePaymentUseCase;
        private readonly IUpdatePaymentUseCase _updatePaymentUseCase = updatePaymentUseCase;
        private readonly ICreatePaymentUseCase _createPaymentUseCase = createPaymentUseCase;


        // POST: PaymentsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        [HttpGet("/id")]
        public ActionResult Edit(Guid id)
        {
            var payment = _getPaymentUseCase.CreatePayment(id);
            return ActionResult();
        }

        
        [HttpPost]
        public ActionResult Update(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        
        [HttpDelete]
        public ActionResult Delete(Guid id)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch(Exception ex) {
            {
                return ex;
            }
        }
    }
}
