using Microsoft.AspNetCore.Mvc;
using UsingDependencies.Services;

namespace UsingDependencies.Controllers
{
    public class CalcController : Controller
    {
        private readonly CalcService _calcService;

        public CalcController(CalcService calcService)
        {
            _calcService = calcService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(double num1, double num2, string operation)
        {
            try
            {
                double result = operation switch
                {
                    "add" => _calcService.Add(num1, num2),
                    "sub" => _calcService.Subtract(num1, num2),
                    "mul" => _calcService.Multiply(num1, num2),
                    "div" => _calcService.Divide(num1, num2),
                    _ => 0
                };

                ViewBag.Result = result;
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            ViewBag.Num1 = num1;
            ViewBag.Num2 = num2;
            ViewBag.Operation = operation;

            return View();
        }
    }
}
