using System.Collections.Generic;
using webappp.Models;
using webappp.DAL;
using Repository.RepositoryContracts;
using System.Data.SqlClient;
using System.Collections;
using Services.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
namespace Services.Services
{
public class UserService : IUserService
{
private readonly IUserRepository _UserRepository;
private readonly IUnitofWork _unitOfWork;
public UserService(IUserRepository objUserRepository, IUnitofWork unitOfWork)
{
 _UserRepository = objUserRepository;
 _unitOfWork = unitOfWork;
}
#region IUserService Members
public IEnumerable<User> GetUsers()
{
 return _UserRepository.GetAll();
}
public IQueryable<User> GetUsers(Expression<Func<User, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _UserRepository.GetMany(where);
}
public User GetUserById(int id)
{
 return _UserRepository.GetById(id);
}
public void InsertUser(User objUser)
{
_UserRepository.Add(objUser);
_unitOfWork.Commit();
}
public void InsertBulkUser(IEnumerable<User> objUser)
{
foreach (var item in objUser)
{
 _UserRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateUser(User objUser)
{
   _UserRepository.Update(objUser);
   _unitOfWork.Commit();
 }
public void DeleteUser(User objUser)
{
    _UserRepository.Delete(objUser);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _UserRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _UserRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_UserRepository != null)
       {
           _UserRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~UserService()
 {
     Dispose();
 }
}
}
