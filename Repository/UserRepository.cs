using Core;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class UserRepository : CRUDRepository<User>
    {
        UserRepository(AbstractContext<User> cntxt) : base(cntxt) { }
    }
}
