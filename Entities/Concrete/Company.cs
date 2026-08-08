using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class Company : IEntity
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<Catalog> Catalogs { get; set; } = new List<Catalog>();

    }
}
