using IDAL;
using IService;
using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class DroneService : BaseService, IDroneService
    {
        public DroneService(IDbContext dbConfig) : base(dbConfig) { }

        /// <summary>
        /// 获取所有的无人机信息
        /// </summary>
        /// <returns></returns>
        public Result<List<DroneEntity>> GetAllDrones()
        {
            Result<List<DroneEntity>> result = new Result<List<DroneEntity>>();
            result.State = true;
            result.Exception = "OK";

            try
            {
                var drones = Query<DroneEntity>(d => d.State == 1);
                result.Data = drones.ToList();
            }
            catch(Exception ex)
            {
                result.State = false;
                result.Exception = ex.Message;
            }

            return result;
        }
    }
}
