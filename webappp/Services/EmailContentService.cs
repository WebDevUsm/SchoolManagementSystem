using System.Collections.Generic;
using webappp.Models;
using Repository.RepositoryContracts;
using System.Data.SqlClient;
using System.Collections;
using Services.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
using webappp.DAL;
namespace Services.Services
{
public class EmailContentService : IEmailContentService
{
private readonly IEmailContentRepository _EmailContentRepository;
private readonly IUnitofWork _unitOfWork;
public EmailContentService(IEmailContentRepository objEmailContentRepository, IUnitofWork unitOfWork)
{
 _EmailContentRepository = objEmailContentRepository;
 _unitOfWork = unitOfWork;
}
#region IEmailContentService Members
public IEnumerable<EmailContent> GetEmailContents()
{
 return _EmailContentRepository.GetAll();
}
public IQueryable<EmailContent> GetEmailContents(Expression<Func<EmailContent, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _EmailContentRepository.GetMany(where);
}
public EmailContent GetEmailContentById(int id)
{
 return _EmailContentRepository.GetById(id);
}
public void InsertEmailContent(EmailContent objEmailContent)
{
_EmailContentRepository.Add(objEmailContent);
_unitOfWork.Commit();
}
public void InsertBulkEmailContent(IEnumerable<EmailContent> objEmailContent)
{
foreach (var item in objEmailContent)
{
 _EmailContentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateEmailContent(EmailContent objEmailContent)
{
   _EmailContentRepository.Update(objEmailContent);
   _unitOfWork.Commit();
 }
public void DeleteEmailContent(EmailContent objEmailContent)
{
    _EmailContentRepository.Delete(objEmailContent);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _EmailContentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _EmailContentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_EmailContentRepository != null)
       {
           _EmailContentRepository.Dispose();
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
 ~EmailContentService()
 {
     Dispose();
 }
}
}
