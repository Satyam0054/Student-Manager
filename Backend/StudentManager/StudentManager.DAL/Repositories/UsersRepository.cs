using StudentManager.DAL.Context;
using StudentManager.DAL.Entities;
using StudentManager.DAL.Interfaces;

namespace StudentManager.DAL.Repositories
{
    public class UsersRepository : GenericRepository<Users>, IUsersRepository
    {
        public UsersRepository(AppDbContext context) : base(context) { }
    }
}