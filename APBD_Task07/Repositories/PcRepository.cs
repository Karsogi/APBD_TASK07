using APBD_Task07.Data;
using APBD_Task07.Models;
using APBD_Task07.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace APBD_Task07.Repositories;

public class PcRepository : IPcRepository
{
    private readonly AppDbContext _context;

    public PcRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Pc>> GetAllAsync()
    {
        return await _context.Pcs.ToListAsync();
    }

    public async Task<Pc?> GetByIdAsync(int id)
    {
        return await _context.Pcs
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<PcComponent>> GetComponentsAsync(int id)
    {
        return await _context.PcComponents
            .Include(pc => pc.Component)
            .Where(pc => pc.PcId == id)
            .ToListAsync();
    }

    public async Task<Pc> CreateAsync(Pc pc)
    {
        await _context.Pcs.AddAsync(pc);

        await _context.SaveChangesAsync();

        return pc;
    }

    public async Task<bool> UpdateAsync(int id, Pc pc)
    {
        var existingPc = await _context.Pcs
            .FirstOrDefaultAsync(p => p.Id == id);

        if (existingPc == null)
            return false;

        existingPc.Name = pc.Name;
        existingPc.Weight = pc.Weight;
        existingPc.Warranty = pc.Warranty;
        existingPc.CreatedAt = pc.CreatedAt;
        existingPc.Stock = pc.Stock;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingPc = await _context.Pcs
            .FirstOrDefaultAsync(p => p.Id == id);

        if (existingPc == null)
            return false;

        _context.Pcs.Remove(existingPc);

        await _context.SaveChangesAsync();

        return true;
    }
}