using System;
using backend.Data;
using backend.Entities;
using backend.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class ServicesService(AppDbContext context) : IServicesService
{
    public async Task<Service> AddService(Service service)
    {
        context.Service.Add(service);
        await context.SaveChangesAsync();
        return service;
    }

    public async Task<IReadOnlyList<Service>> GetAllServices()
    {
        return await context.Service.ToListAsync();
    }

    public async Task<bool> SaveChanges()
    {
        return await context.SaveChangesAsync() > 0;
    }
}
