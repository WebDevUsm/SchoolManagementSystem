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
public interface IAppConfigurationService : IDisposable
{
 IEnumerable<AppConfiguration> GetAppConfigurations();
IQueryable<AppConfiguration> GetAppConfigurations(Expression<Func<AppConfiguration, bool>> where);
AppConfiguration GetAppConfigurationById(int id);
void InsertAppConfiguration(AppConfiguration objAppConfiguration);
void InsertBulkAppConfiguration(IEnumerable<AppConfiguration> objAppConfiguration);
void UpdateAppConfiguration(AppConfiguration objAppConfiguration);
void DeleteAppConfiguration(AppConfiguration objAppConfiguration);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
