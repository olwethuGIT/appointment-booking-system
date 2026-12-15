using System;
using backend.Data;
using backend.Entities;
using backend.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class BranchService(AppDbContext context) : IBranchService
{
    public async Task<Branch> AddBranch(Branch branch)
    {
        context.Branch.Add(branch);
        await context.SaveChangesAsync();
        return branch;
    }

    public async Task<IReadOnlyList<Branch>> GetAllBranches()
    {
        return await context.Branch.ToListAsync();
    }

    public async Task<bool> SaveChanges()
    {
        return await context.SaveChangesAsync() > 0;
    }
}
