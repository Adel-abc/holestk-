namespace final_revision.Repositories.Generic
{
    public interface IGenericRepo<T> where T : class
    {
        Task add(T item);
        Task remove(T item);
        Task<List<T>> GetAlL();
        Task<T> GetById(int id);
        Task SaveChange();
    }
}
