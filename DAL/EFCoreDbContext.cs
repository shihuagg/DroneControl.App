using EFCore;
using IDAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    /// <summary>
    /// 封装EFCoreContext的实例化过程
    /// </summary>
    public class EFCoreDbContext : IDbContext
    {
        EFCoreContext eFCoreContext = null;
        public EFCoreDbContext()
        {
            eFCoreContext = new EFCoreContext();
        }
        public EFCoreContext GetDbContext()
        {
            return eFCoreContext;
        }
    }
}
