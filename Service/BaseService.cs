using EFCore;
using IDAL;
using IService;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class BaseService : IBaseService
    {
        /// <summary>
        /// 数据库交互入口
        /// </summary>
        public EFCoreContext dbContext {  get; set; }

        public BaseService(IDbContext dbConfig)
        {
            dbContext = dbConfig.GetDbContext();
        }

        #region 提交修改
        /// <summary>
        /// 立即保存所有对数据所做的修改
        /// 并确保这些修改作为一个事务提交到数据库中
        /// </summary>
        public void Commit()
        {
            this.dbContext.SaveChanges();
        }
        #endregion

        #region 删除
        /// <summary>
        /// 根据主键删除数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="Id"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void Delete<T>(int Id) where T : class
        {
            T t = this.Find<T>(Id);//也可以附加
            if (t == null) throw new Exception("t is null");
            this.dbContext.Set<T>().Remove(t);
            this.Commit();
        }

        /// <summary>
        /// 删除单条数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void Delete<T>(T t) where T : class
        {
            if (t == null) throw new Exception("t is null");
            this.dbContext.Set<T>().Attach(t);
            this.dbContext.Set<T>().Remove(t);
            this.Commit();
        }

        /// <summary>
        /// 删除多条数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tList"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void Delete<T>(IEnumerable<T> tList) where T : class
        {
            foreach (var t in tList)
            {
                this.dbContext.Set<T>().Attach(t);
            }
            this.dbContext.Set<T>().RemoveRange(tList);
            this.Commit();
        }
        #endregion

        #region 查询
        /// <summary>
        /// 根据id查询
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public T Find<T>(int id) where T : class
        {
            return this.dbContext.Set<T>().Find(id);
        }

        /// <summary>
        /// 根据条件查询
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="funcWhere"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public IQueryable<T> Query<T>(Expression<Func<T, bool>> funcWhere) where T : class
        {
            return this.dbContext.Set<T>().Where<T>(funcWhere);
        }
        #endregion

        #region 新增
        /// <summary>
        /// 新增单挑数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public T Insert<T>(T t) where T : class
        {
            this.dbContext.Set<T>().Add(t);
            this.Commit();
            return t;
        }

        /// <summary>
        /// 新增多条数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tList"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public IEnumerable<T> Insert<T>(IEnumerable<T> tList) where T : class
        {
            this.dbContext.Set<T>().AddRange(tList);
            this.Commit();//写在这里  就不需要单独commit  不写就需要 
            return tList;
        }
        #endregion

        #region 更新
        /// <summary>
        /// 更新单条数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="t"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void Update<T>(T t) where T : class
        {
            if (t == null) throw new Exception("t is null");

            this.dbContext.Set<T>().Attach(t);//将数据附加到上下文，支持实体修改和新实体，重置为UnChanged
            this.dbContext.Entry<T>(t).State = EntityState.Modified;
            this.Commit();
        }

        /// <summary>
        /// 更新多条数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="tList"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void Update<T>(IEnumerable<T> tList) where T : class
        {
            foreach (var t in tList)
            {
                this.dbContext.Set<T>().Attach(t);
                this.dbContext.Entry<T>(t).State = EntityState.Modified;
            }
            this.Commit();
        }
        #endregion 
    }
}
