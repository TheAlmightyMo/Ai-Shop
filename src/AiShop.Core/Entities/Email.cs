using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities
{
    public class Email :BaseEntity
    {
        public string Subject { get; set; }
        public string Body { get; set; }
        public string To { get; set; }
        public IList<IFormFile>? Attachments { get; set; }
    }
}
