using webappp.Models;
using webappp.DAL;
using Repository.RepositoryContracts;
using webappp.Repository;
namespace Repository.Repository
{
public class EmailContentRepository : BaseRepository<EmailContent>, IEmailContentRepository
{
 public EmailContentRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
