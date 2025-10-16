using Microsoft.EntityFrameworkCore;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore
{
    /// <summary>
    /// 数据库交互入口
    /// </summary>
    public class EFCoreContext:DbContext
    {
        // 配置数据库连接 
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=AirSim;User Id=sa;Password=root;");
        }

        // 对接数据库
        public DbSet<DroneEntity> Drones { get; set; }
        public DbSet<SceneEntity> Scenes { get; set; }
    }
}
