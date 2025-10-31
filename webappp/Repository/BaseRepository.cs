using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;
using System.Dynamic;
using System.Linq.Expressions;
using log4net;
using webappp.DAL;
using webappp.DataContext;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Collections;
using Microsoft.Extensions.Configuration;
using webappp.RepositoryContracts;
using System.Data.SqlClient;

namespace webappp.Repository
{
    public abstract class BaseRepository<T> : IRepository<T>
         where T : class
    {
        private AppDbContext _context;
        private DbSet<T> _dbset;
        private static readonly ILog log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dbFactory"></param>
        protected BaseRepository(IDbFactory dbFactory)
        {
            DbFactory = dbFactory;
            _dbset = Context.Set<T>();
        }
        /// <summary>
        /// 
        /// </summary>
        protected IDbFactory DbFactory
        {
            get;
            private set;
        }


        /// <summary>
        /// 
        /// </summary>
        protected DbContext Context
        {
            get
            {
                return _context ?? (_context = DbFactory.Get());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        public virtual void Add(T entity)
        {
            //   _dbset.Add(entity);
            _context.Entry(entity).State = EntityState.Added;
            //    _context.Entry(entity).CurrentValues.SetValues(EntityState.Added);

            _context.SaveChanges();
            // CreatePhysicalFileFolder();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        public virtual void Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            _context.SaveChanges();
            //_context.Entry(entity).CurrentValues.SetValues(EntityState.Modified);    
            // CreatePhysicalFileFolder();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        public virtual void Delete(T entity)
        {
            _dbset.Remove(entity);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="where"></param>
        public void Delete(Func<T, Boolean> where)
        {
            IEnumerable<T> objects = _dbset.Where<T>(where).AsEnumerable();
            foreach (T obj in objects)
                _dbset.Remove(obj);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual T GetById(long id)
        {
            return _dbset.Find(id);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<T> GetAll()
        {

            return _dbset.ToList();

        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <returns></returns>
        //public virtual IQueryable<T> GetAllTemp()
        //{
        //    return _dbset.AsQueryable();
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="where"></param>
        /// <returns></returns>
        public virtual IQueryable<T> GetMany(Expression<Func<T, bool>> where)
        {
            return _dbset.AsQueryable().Where(where);
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="where"></param>
        ///// <returns></returns>
        public virtual IQueryable<T> GetManyAsIQueryable(Expression<Func<T, bool>> where)
        {
            return _dbset.Where(where);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="where"></param>
        /// <returns></returns>
        public T Get(Expression<Func<T, bool>> where)
        {
            return _dbset.Where(where).FirstOrDefault<T>();
        }




        public List<dynamic> ExcuteSpAnonmious<T>(string query, SqlParameter[] Parameters)
        {
            List<dynamic> returnList = new List<dynamic>();



            var dbCommand = _context.Database.GetDbConnection().CreateCommand();
            dbCommand.Connection.Open();

            dbCommand.CommandText = query;
            dbCommand.CommandType = System.Data.CommandType.StoredProcedure;


            var parameter1 = dbCommand.CreateParameter();
            parameter1.ParameterName = Parameters[0].ParameterName;
            parameter1.Value = Parameters[0].Value;
            dbCommand.Parameters.Add(parameter1);

            var parameter2 = dbCommand.CreateParameter();
            parameter2.ParameterName = Parameters[1].ParameterName;
            parameter2.Value = Parameters[1].Value;
            dbCommand.Parameters.Add(parameter2);

            var parameter3 = dbCommand.CreateParameter();
            parameter3.ParameterName = Parameters[2].ParameterName;
            parameter3.Value = Parameters[2].Value;
            dbCommand.Parameters.Add(parameter3);

            DbDataReader reader = dbCommand.ExecuteReader(System.Data.CommandBehavior.CloseConnection);

            while (reader.Read())
            {
                returnList.Add(SqlDataReaderToExpando(reader));
            }

            return returnList;



        }


        public DataSet ExcuteSp(string query, List<SqlParameter> Parameters = null, int dataTableCount = 1)
        {
            DataSet returnList = new DataSet();



            var dbCommand = _context.Database.GetDbConnection().CreateCommand();
            try
            {
                returnList = new DataSet();
                try
                {
                    //dbCommand.Connection.Close();
                }
                catch (Exception ex)
                {

                }
                string state = dbCommand.Connection.State.ToString();

                if (state == "Closed")
                {
                    dbCommand.Connection.Open();
                }


                dbCommand.CommandText = query;
                dbCommand.CommandType = System.Data.CommandType.StoredProcedure;
                if (Parameters != null)
                {
                    foreach (var param in Parameters)
                    {
                        var parameter1 = dbCommand.CreateParameter();
                        parameter1.ParameterName = param.ParameterName;
                        if (param.Value is string)
                        {
                            parameter1.Value = param.Value.ToString().Replace("'", "''");
                        }
                        else
                        {
                            parameter1.Value = param.Value;
                        }

                        dbCommand.Parameters.Add(parameter1);
                    }
                }

                LoadOption lOption = new LoadOption();
                List<DataTable> dt = new List<DataTable>();
                for (int i = 0; i < dataTableCount; i++)
                {
                    DataTable dt1 = new DataTable();
                    dt1.TableName = "table" + i;
                    dt.Add(dt1);
                    returnList.Tables.Add(dt1);
                }

                returnList.Load(dbCommand.ExecuteReader(System.Data.CommandBehavior.CloseConnection), lOption, dt.ToArray());

            }
            catch (Exception ex)
            {
                returnList = new DataSet();
                string state = dbCommand.Connection.State.ToString();

                if (state == "Closed")
                {
                    dbCommand.Connection.Open();
                }

                dbCommand.CommandText = query;
                dbCommand.CommandType = System.Data.CommandType.Text;
                if (Parameters != null)
                {
                    foreach (var param in Parameters)
                    {
                        var parameter1 = dbCommand.CreateParameter();
                        parameter1.ParameterName = param.ParameterName;
                        if (param.Value is string)
                        {
                            parameter1.Value = param.Value.ToString().Replace("'", "''");
                        }
                        else
                        {
                            parameter1.Value = param.Value;
                        }

                        dbCommand.Parameters.Add(parameter1);
                    }
                }

                LoadOption lOption = new LoadOption();
                List<DataTable> dt = new List<DataTable>();
                for (int i = 0; i < dataTableCount; i++)
                {
                    DataTable dt1 = new DataTable();
                    dt1.TableName = "table" + i;
                    dt.Add(dt1);
                    returnList.Tables.Add(dt1);
                }

                returnList.Load(dbCommand.ExecuteReader(System.Data.CommandBehavior.CloseConnection), lOption, dt.ToArray());
            }
            finally
            {
                try
                {
                    //dbCommand.Connection.Close();

                    //dbCommand.Connection.Dispose();
                    //dbCommand.Dispose();
                }
                catch (Exception ex2)
                {

                }
            }

            return returnList;



        }

        public string GetConnectionString()
        {



            return _context.Database.GetDbConnection().ConnectionString;

        }

        public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
        {
            dynamic result;
            var dbCommand = _context.Database.GetDbConnection().CreateCommand();
            try
            {

                //  var dbCommand = _context.Database.Connection.CreateCommand();
                dbCommand.Connection.Open();

                dbCommand.CommandText = query;
                dbCommand.CommandType = System.Data.CommandType.StoredProcedure;
                foreach (var param in Parameters)
                {
                    var parameter1 = dbCommand.CreateParameter();
                    parameter1.ParameterName = param.ParameterName;
                    parameter1.Value = param.Value.ToString().Replace("'", "''");
                    dbCommand.Parameters.Add(parameter1);
                }
                result = dbCommand.ExecuteScalar();
            }
            catch (Exception ex)
            {


                dbCommand.CommandText = query;
                dbCommand.CommandType = System.Data.CommandType.Text;
                foreach (var param in Parameters)
                {
                    var parameter1 = dbCommand.CreateParameter();
                    parameter1.ParameterName = param.ParameterName;
                    parameter1.Value = param.Value.ToString().Replace("'", "''");
                    dbCommand.Parameters.Add(parameter1);
                }
                try
                {
                    result = dbCommand.ExecuteScalar();
                }
                catch (Exception ex2)
                {
                    result = dbCommand.ExecuteNonQuery();
                }

            }
            finally
            {
                dbCommand.Connection.Close();

                //dbCommand.Connection.Dispose();
                dbCommand.Dispose();
            }

            return result;
        }


        private dynamic SqlDataReaderToExpando(DbDataReader reader)
        {
            var expandoObject = new ExpandoObject() as IDictionary<string, object>;

            for (var i = 0; i < reader.FieldCount; i++)
                expandoObject.Add(reader.GetName(i), reader[i]);

            return expandoObject;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>


        public int ExcuteStoreProc(string query, SqlParameter[] Parameters)
        {
            return _context.Database.ExecuteSqlRaw(query, Parameters);

        }




        /// <summary>
        /// 
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>


        public void Dispose()
        {
            //Dispose(true);
            //GC.SuppressFinalize(this);
        }

        public virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                //if (_context != null)
                //{
                //    _context.Dispose();
                //    _context = null;
                //}
                //if (_dbset != null)
                //{

                //    _dbset = null;
                //}

            }
        }

        //~BaseRepository()
        //{
        //    Dispose();
        //}

        public void CreatePhysicalFileFolder()
        {
            try
            {
                List<SqlParameter> param = new List<SqlParameter>();

                ExecuteScalar("PFM.prc_CreatePhysicalFileFolder", param.ToArray());
            }
            catch (Exception ex)
            {
                log.Fatal("CreatePhysicalFileFolder", ex);
            }
        }
        public void InsertDataTable(Dictionary<string, string> columlist, string DB_TableName, DataTable dt)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                                                                              .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                                                                              .AddJsonFile("appsettings.json")
                                                                              .Build();
            string connectionString = EncryptUtil.DecryptString(configuration.GetConnectionString("DefaultConnection"));


            try
            {

                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();
                    using (SqlBulkCopy copy = new SqlBulkCopy(cn))
                    {
                        if (columlist != null && columlist.Count > 0)
                        {
                            List<string> keyList = new List<string>(columlist.Keys);

                            for (int i = 0; i < keyList.Count; i++)
                            {
                                string key = keyList[i];
                                copy.ColumnMappings.Add(key, columlist[key].ToString());

                            }
                        }
                        copy.DestinationTableName = DB_TableName;
                        copy.WriteToServer(dt);
                        copy.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


    }
}
