using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Infolariet.Domain.Entity
{
    public class Entity
    {
        [Key]
        public Guid ID { get; init; }
        public Entity()
        {
            ID = Guid.NewGuid();
        }
    }
}