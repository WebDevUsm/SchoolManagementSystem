using System;
using System.Collections.Generic;
using webappp.Models;
using System.Collections;
using System.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Services.Contracts
{
public interface IUserService : IDisposable
{
 IEnumerable<User> GetUsers();
IQueryable<User> GetUsers(Expression<Func<User, bool>> where);
User GetUserById(int id);
void InsertUser(User objUser);
void InsertBulkUser(IEnumerable<User> objUser);
void UpdateUser(User objUser);
void DeleteUser(User objUser);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
