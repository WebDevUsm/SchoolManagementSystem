using webappp.Models;
using webappp.DAL;
using Repository.RepositoryContracts;
using webappp.Repository;
namespace Repository.Repository
{
public class RoleRepository : BaseRepository<Role>, IRoleRepository
{
 public RoleRepository(IDbFactory dbFactory) 
: base(dbFactory)
{
 }
 }
}
