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
    public class SceneService : BaseService, ISceneService
    {
        public SceneService(IDbContext dbConfig) : base(dbConfig) { }

        /// <summary>
        /// 获取所有仿真场景
        /// </summary>
        /// <returns></returns>
        public Result<List<SceneEntity>> GetAllScenes()
        {
            Result<List<SceneEntity>> result = new Result<List<SceneEntity>>();
            result.State = true;
            result.Exception = "OK";

            try
            {
                var scenes = Query<SceneEntity>(s => s.State == 1);
                result.Data = scenes.ToList();
            }
            catch (Exception ex)
            {
                result.State = false;
                result.Exception = ex.Message;
            }

            return result;
        }
    }
}
