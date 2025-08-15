using ContactService.Application.Interfaces;
using ContactService.Domain.Entities;
using ContactService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ContactService.Infrastructure.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly ContactServiceDbContext _context;

        public PersonRepository(ContactServiceDbContext context)
        {
            _context = context;
        }

        public async Task<Person> AddAsync(Person entity)
        {
            await _context.Persons.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(Person entity)
        {
            _context.Persons.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Person>> GetAllAsync()
        {
            return await _context.Persons.ToListAsync();
        }

        public async Task<Person?> GetByIdAsync(Guid id)
        {
            return await _context.Persons.FindAsync(id);
        }
        
        public async Task<Person?> GetPersonWithDetailsAsync(Guid id)
        {
            return await _context.Persons
                .Include(p => p.ContactInfos)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task UpdateAsync(Person entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
