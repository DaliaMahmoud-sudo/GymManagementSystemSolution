using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.Repository
{
    public class MembershipRepo : GenericRepo<Memberships>, IMembershipRepo
    {
        private readonly GymDBContext _dBContext;

        public MembershipRepo(GymDBContext dBContext) : base(dBContext)
        {
            _dBContext = dBContext;
        }
     
    }
}
