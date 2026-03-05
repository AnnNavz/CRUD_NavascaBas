using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CRUD_NavascaBas.MVVM.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string ModelName { get; set; }
        public string assignedDriver { get; set; }
        public bool IsActive { get; set; }
    }
}
