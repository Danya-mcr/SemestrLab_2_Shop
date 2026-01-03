namespace Core
{
    public interface IRepository<T> where T : class
    {
        abstract List<T> ReadAll();
        abstract T ReadById(Guid id);
        abstract void Create (T obj);
        abstract void Update(T obj);
        abstract void Delete(Guid id);
    }
}
