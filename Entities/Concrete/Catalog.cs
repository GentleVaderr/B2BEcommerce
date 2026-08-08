using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class Catalog : IEntity
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public ICollection<Category> Categories { get; set; } = new List<Category>();
        public ICollection<Company> Companies { get; set; } = new List<Company>();
    }
}
