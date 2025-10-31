using webappp.Models;
using webappp.DAL;
using Repository.RepositoryContracts;
using webappp.Repository;
namespace Repository.Repository
{
public class UserRepository : BaseRepository<User>, IUserRepository
{
 public UserRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
