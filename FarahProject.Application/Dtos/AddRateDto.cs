using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public class AddRateDto
    {
        public double  Rate { get; set; }
        public Guid ProductId { get; set; }
    }
}
