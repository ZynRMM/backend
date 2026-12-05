using Zyn.Infra.Database.Context;
using Zyn.Infra.Database.Entities;

namespace Zyn.Infra.Repository;
 
public class DeviceRepository(DBContext _context) : BaseRepository<Device>(_context)
{
}