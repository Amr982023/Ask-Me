using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AskMe.Application.DTOs.Response
{
    public record FileContent(byte[] Data, string ContentType);
}
