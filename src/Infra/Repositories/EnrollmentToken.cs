using Zyn.Infra.Database.Context;
using Zyn.Infra.Database.Entities;

namespace Zyn.Infra.Repository;

public class EnrollmentTokenRepository(DBContext _context) : BaseRepository<EnrollmentToken>(_context)
{
}
