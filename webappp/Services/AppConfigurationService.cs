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
public class AppConfigurationService : IAppConfigurationService
{
private readonly IAppConfigurationRepository _AppConfigurationRepository;
private readonly IUnitofWork _unitOfWork;
public AppConfigurationService(IAppConfigurationRepository objAppConfigurationRepository, IUnitofWork unitOfWork)
{
 _AppConfigurationRepository = objAppConfigurationRepository;
 _unitOfWork = unitOfWork;
}
#region IAppConfigurationService Members
public IEnumerable<AppConfiguration> GetAppConfigurations()
{
 return _AppConfigurationRepository.GetAll();
}
public IQueryable<AppConfiguration> GetAppConfigurations(Expression<Func<AppConfiguration, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AppConfigurationRepository.GetMany(where);
}
public AppConfiguration GetAppConfigurationById(int id)
{
 return _AppConfigurationRepository.GetById(id);
}
public void InsertAppConfiguration(AppConfiguration objAppConfiguration)
{
_AppConfigurationRepository.Add(objAppConfiguration);
_unitOfWork.Commit();
}
public void InsertBulkAppConfiguration(IEnumerable<AppConfiguration> objAppConfiguration)
{
foreach (var item in objAppConfiguration)
{
 _AppConfigurationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAppConfiguration(AppConfiguration objAppConfiguration)
{
   _AppConfigurationRepository.Update(objAppConfiguration);
   _unitOfWork.Commit();
 }
public void DeleteAppConfiguration(AppConfiguration objAppConfiguration)
{
    _AppConfigurationRepository.Delete(objAppConfiguration);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AppConfigurationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AppConfigurationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AppConfigurationRepository != null)
       {
           _AppConfigurationRepository.Dispose();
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
 ~AppConfigurationService()
 {
     Dispose();
 }
}
}
