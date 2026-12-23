using Ai_Shop.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Services.contract
{
    public interface IEmailService
    {
        Task SendEmailAsync(Email email);
    }
}
