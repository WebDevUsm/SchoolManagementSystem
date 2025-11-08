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
public interface IEmailContentService : IDisposable
{
 IEnumerable<EmailContent> GetEmailContents();
IQueryable<EmailContent> GetEmailContents(Expression<Func<EmailContent, bool>> where);
EmailContent GetEmailContentById(int id);
void InsertEmailContent(EmailContent objEmailContent);
void InsertBulkEmailContent(IEnumerable<EmailContent> objEmailContent);
void UpdateEmailContent(EmailContent objEmailContent);
void DeleteEmailContent(EmailContent objEmailContent);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
