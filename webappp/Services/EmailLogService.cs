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
using webappp.RepositoryContracts;
namespace Services.Services
{
public class EmailLogService : IEmailLogService
{
private readonly IEmailLogRepository _EmailLogRepository;
private readonly IUnitofWork _unitOfWork;
public EmailLogService(IEmailLogRepository objEmailLogRepository, IUnitofWork unitOfWork)
{
 _EmailLogRepository = objEmailLogRepository;
 _unitOfWork = unitOfWork;
}
#region IEmailLogService Members
public IEnumerable<EmailLog> GetEmailLogs()
{
 return _EmailLogRepository.GetAll();
}
public IQueryable<EmailLog> GetEmailLogs(Expression<Func<EmailLog, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _EmailLogRepository.GetMany(where);
}
public EmailLog GetEmailLogById(int id)
{
 return _EmailLogRepository.GetById(id);
}
public void InsertEmailLog(EmailLog objEmailLog)
{
_EmailLogRepository.Add(objEmailLog);
_unitOfWork.Commit();
}
public void InsertBulkEmailLog(IEnumerable<EmailLog> objEmailLog)
{
foreach (var item in objEmailLog)
{
 _EmailLogRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateEmailLog(EmailLog objEmailLog)
{
   _EmailLogRepository.Update(objEmailLog);
   _unitOfWork.Commit();
 }
public void DeleteEmailLog(EmailLog objEmailLog)
{
    _EmailLogRepository.Delete(objEmailLog);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _EmailLogRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _EmailLogRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_EmailLogRepository != null)
       {
           _EmailLogRepository.Dispose();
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
 ~EmailLogService()
 {
     Dispose();
 }
}
}
