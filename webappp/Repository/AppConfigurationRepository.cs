using webappp.Models;
using webappp.DAL;
using Repository.RepositoryContracts;
using webappp.Repository;
namespace Repository.Repository
{
public class AppConfigurationRepository : BaseRepository<AppConfiguration>, IAppConfigurationRepository
{
 public AppConfigurationRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
