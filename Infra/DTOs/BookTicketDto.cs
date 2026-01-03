using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.DTOs
{
    public class BookTicketDto
    {
        public string MovieName { get; set; }
        public string TheatreName { get; set; }
        public int TicketCount { get; set; }
        public string SeatNumber { get; set; }
    }

}
