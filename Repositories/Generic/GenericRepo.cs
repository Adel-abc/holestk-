
using final_revision.ApplicationDbContext;
using Microsoft.EntityFrameworkCore;

namespace final_revision.Repositories.Generic
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        protected readonly AppDbContext db;
        public GenericRepo(AppDbContext context)
        {
            db = context;
        }

        public async Task add(T item)
        {
            await db.Set<T>().AddAsync(item);
            await db.SaveChangesAsync();    
        }

        public async Task<List<T>> GetAlL()
        {
            return await db.Set<T>().ToListAsync();
        }

        public async Task<T> GetById(int id)
        {
            return await db.Set<T>().FindAsync(id);
        }

        public async Task remove(T item)
        {
            db.Set<T>().Remove(item); 
            await db.SaveChangesAsync();
        }

        public async Task SaveChange()
        {
            await db.SaveChangesAsync();
        }
    }
}
