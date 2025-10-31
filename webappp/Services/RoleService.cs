using System.Collections.Generic;
using Repository.RepositoryContracts;
using System.Data.SqlClient;
using System.Collections;
using Services.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
using webappp.DAL;
using webappp.Models;
namespace Services.Services
{
public class RoleService : IRoleService
{
private readonly IRoleRepository _RoleRepository;
private readonly IUnitofWork _unitOfWork;
public RoleService(IRoleRepository objRoleRepository, IUnitofWork unitOfWork)
{
 _RoleRepository = objRoleRepository;
 _unitOfWork = unitOfWork;
}
#region IRoleService Members
public IEnumerable<Role> GetRoles()
{
 return _RoleRepository.GetAll();
}
public IQueryable<Role> GetRoles(Expression<Func<Role, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _RoleRepository.GetMany(where);
}
public Role GetRoleById(int id)
{
 return _RoleRepository.GetById(id);
}
public void InsertRole(Role objRole)
{
_RoleRepository.Add(objRole);
_unitOfWork.Commit();
}
public void InsertBulkRole(IEnumerable<Role> objRole)
{
foreach (var item in objRole)
{
 _RoleRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateRole(Role objRole)
{
   _RoleRepository.Update(objRole);
   _unitOfWork.Commit();
 }
public void DeleteRole(Role objRole)
{
    _RoleRepository.Delete(objRole);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _RoleRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _RoleRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_RoleRepository != null)
       {
           _RoleRepository.Dispose();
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
 ~RoleService()
 {
     Dispose();
 }
}
}
