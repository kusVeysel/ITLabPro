using ITLab.DAL.DB;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITLab.BLL.Repository.Base
{
    public class BaseRespository<T> where T : class
    {
        private ITLabDBEntities db;
        protected DbSet<T> table;
        public BaseRespository()
        {
            db = new ITLabDBEntities();
            table = db.Set<T>();
        }

        public int Save()
        {
            return db.SaveChanges();
        }

        // virtual sanal tablo, override ile ezilebilir
        public virtual void Insert(T obj)
        {
            table.Add(obj);
            Save();
        }

        public List<T> GetAll()
        {
            return table.ToList();
        }

        public T Find(long ID)
        {
            return table.Find(ID);
        }

    }
}
