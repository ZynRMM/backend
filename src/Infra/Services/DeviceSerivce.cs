using Zyn.Infra.Database.Entities;
using Zyn.Infra.Repository;

namespace Zyn.Infra.Service
{
    public class DeviceService(DeviceRepository deviceRepository)
    {
        public async Task<List<Device>> GetDevices()
        {
            return await deviceRepository.FindMany();
        }
        public async Task<Device?> GetById(Guid id)
        {
            return await deviceRepository.FindByID(id);
        }
        public async Task<Device?> SetAlias(Guid id, string alias)
        {
            Device? record = await deviceRepository.FindByID(id);
            if (record == null)
            {
                return null;
            }
            record.Alias = alias;
            return await deviceRepository.Update(id, record);
        }
        public async Task<Device?> Ping(Device device)
        {
            Device? record = await deviceRepository.FindByID(device.Id);
            if (record == null)
            {
                return await deviceRepository.Create(device);
            }
            device.CreatedAt = record.CreatedAt;
            device.CreatedBy = record.CreatedBy;
            device.Alias = record.Alias;
            device.UpdatedAt = DateTime.UtcNow;
            return await deviceRepository.Update(device.Id, device);
        }
    }
}
