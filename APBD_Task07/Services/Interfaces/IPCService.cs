using APBD_Task07.DTOs;

namespace APBD_Task07.Services.Interfaces;

public interface IPcService
{
    Task<IEnumerable<PcDTO>> GetAllAsync();

    Task<IEnumerable<PcComponentDTO>?> GetComponentsAsync(int id);

    Task<PcDTO> CreateAsync(CreatePcDTO dto);

    Task<bool> UpdateAsync(int id, UpdatePcDTO dto);

    Task<bool> DeleteAsync(int id);
}