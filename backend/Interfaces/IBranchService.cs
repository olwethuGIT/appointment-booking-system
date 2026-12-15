using backend.Entities;
namespace backend.Interfaces;

public interface IBranchService
{
    Task<IReadOnlyList<Branch>> GetAllBranches();
    Task<Branch> AddBranch(Branch branch);
    Task<bool> SaveChanges();
}
