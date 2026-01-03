using Core;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class OrderRepository : CRUDRepository<Order>
    {
        public OrderRepository(AbstractContext<Order> cntxt) : base(cntxt){ }
    }
}
