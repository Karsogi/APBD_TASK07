using APBD_Task07.Models;

namespace APBD_Task07.Repositories.Interfaces;

public interface IPcRepository
{
    Task<IEnumerable<Pc>> GetAllAsync();

    Task<Pc?> GetByIdAsync(int id);

    Task<IEnumerable<PcComponent>> GetComponentsAsync(int id);

    Task<Pc> CreateAsync(Pc pc);

    Task<bool> UpdateAsync(int id, Pc pc);

    Task<bool> DeleteAsync(int id);
}