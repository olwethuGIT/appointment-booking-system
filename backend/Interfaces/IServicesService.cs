using System;
using System.Threading.Tasks;
using backend.Entities;
namespace backend.Interfaces;

public interface IServicesService
{
    Task<IReadOnlyList<Service>> GetAllServices();
    Task<Service> AddService(Service service);
    Task<bool> SaveChanges();
}
