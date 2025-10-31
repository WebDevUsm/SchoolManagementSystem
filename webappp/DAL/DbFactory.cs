using webappp.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webappp.Models;
using webappp.DataContext;


namespace webappp.DAL
{
    public class DbFactory : IDbFactory
    {
        private AppDbContext _context;
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public AppDbContext Get()
        {
            Dispose(true);
            return _context ?? (_context = new AppDbContext());
        }

        #region Dispose

        private bool _disposed;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing"></param>
        public virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_context != null)
                {
                    //_context.Dispose();
                    //_context = null;
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion
        ~DbFactory()
        {
            Dispose();
        }
    }
}
