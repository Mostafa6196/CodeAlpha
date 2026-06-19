using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Simple_URL_Shortener.Controllers
{
    public class URLController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}