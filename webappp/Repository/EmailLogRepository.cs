using webappp.Models;
using webappp.DAL;
using Repository.RepositoryContracts;
using webappp.Repository;
using webappp.RepositoryContracts;
namespace Repository.Repository
{
public class EmailLogRepository : BaseRepository<EmailLog>, IEmailLogRepository
{
 public EmailLogRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
