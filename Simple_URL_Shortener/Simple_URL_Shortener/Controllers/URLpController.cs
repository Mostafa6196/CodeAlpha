using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Simple_URL_Shortener.Data;
using Simple_URL_Shortener.Helper;
using Simple_URL_Shortener.Models;

namespace Simple_URL_Shortener.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class URLpController : ControllerBase
    {
        private readonly Simple_URL_ShortenerDbContext _context;

        public URLpController(Simple_URL_ShortenerDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Shorten([FromBody]UrlViewModel model)
        {
            string code = ShortCodeGenerator.Generate();

            var url = new Url
            {
                OriginalUrl = model.OriginalUrl,
                ShortCode = code
            };

            _context.urls.Add(url);
            _context.SaveChanges();

            string shortUrl =
                $"{Request.Scheme}://{Request.Host}/api/urlp/{code}";

            return Ok(new
            {
                OriginalUrl = url.OriginalUrl,
                ShortCode = url.ShortCode,
                ShortUrl = shortUrl
            });
            }

        [HttpGet("{code}")]
        public IActionResult RedirectToOriginal(string code)
        {
            var url = _context.urls
                .FirstOrDefault(x => x.ShortCode == code);

            if (url == null)
                return NotFound(new
                {
                    Message = "URL not found"
                });

            return Redirect(url.OriginalUrl);
        }
        
    }
}