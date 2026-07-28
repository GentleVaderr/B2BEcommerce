using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class CompanyCategory
    {
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
