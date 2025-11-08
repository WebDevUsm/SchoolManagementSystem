using System;
using System.Collections.Generic;
using System.Collections;
using System.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using webappp.Models;
namespace Services.Contracts
{
public interface IEmailLogService : IDisposable
{
 IEnumerable<EmailLog> GetEmailLogs();
IQueryable<EmailLog> GetEmailLogs(Expression<Func<EmailLog, bool>> where);
EmailLog GetEmailLogById(int id);
void InsertEmailLog(EmailLog objEmailLog);
void InsertBulkEmailLog(IEnumerable<EmailLog> objEmailLog);
void UpdateEmailLog(EmailLog objEmailLog);
void DeleteEmailLog(EmailLog objEmailLog);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
