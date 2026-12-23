using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Alonchik.Controllers
{
    [Route("[controller]")]
    public class AirConditionController : Controller
    {
        private readonly ILogger<AirConditionController> _logger;

        public AirConditionController(ILogger<AirConditionController> logger)
        {
            _logger = logger;
        }

        [HttpGet("Order")]
         public IActionResult Order()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}