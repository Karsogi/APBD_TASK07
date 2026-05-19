using APBD_Task07.DTOs;
using APBD_Task07.Models;
using APBD_Task07.Repositories.Interfaces;
using APBD_Task07.Services.Interfaces;

namespace APBD_Task07.Services;

public class PcService : IPcService
{
    private readonly IPcRepository _repository;

    public PcService(IPcRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PcDTO>> GetAllAsync()
    {
        var pcs = await _repository.GetAllAsync();

        return pcs.Select(p => new PcDTO
        {
            Id = p.Id,
            Name = p.Name,
            Weight = p.Weight,
            Warranty = p.Warranty,
            CreatedAt = p.CreatedAt,
            Stock = p.Stock
        });
    }

    public async Task<IEnumerable<PcComponentDTO>?> GetComponentsAsync(int id)
    {
        var pc = await _repository.GetByIdAsync(id);

        if (pc == null)
            return null;

        var components = await _repository.GetComponentsAsync(id);

        return components.Select(c => new PcComponentDTO
        {
            ComponentCode = c.ComponentCode,
            ComponentName = c.Component.Name,
            Amount = c.Amount
        });
    }

    public async Task<PcDTO> CreateAsync(CreatePcDTO dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        var created = await _repository.CreateAsync(pc);

        return new PcDTO
        {
            Id = created.Id,
            Name = created.Name,
            Weight = created.Weight,
            Warranty = created.Warranty,
            CreatedAt = created.CreatedAt,
            Stock = created.Stock
        };
    }

    public async Task<bool> UpdateAsync(int id, UpdatePcDTO dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        return await _repository.UpdateAsync(id, pc);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }
}