using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Simple_URL_Shortener.Models
{
    public class Url
    {
        public int Id { get; set; }

        public string OriginalUrl { get; set; }

        public string ShortCode { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}