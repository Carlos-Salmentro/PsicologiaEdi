namespace SitePsicologia.Repositorio.Interfaces
{
    public interface IRepositorioBase <T>
    {
        public void Adicionar(T entidade);
        public Task AdicionarAsync(T entidade);
        public void Excluir(T entidade);
        public void ExcluirVarios (IEnumerable<T> entidades);
        public void Atualizar(T entidade);
        public Task AtualizarAsync(T entidade);
        public Task<T> BuscarPorIdAsync(int id);
        public void AdicionarVarios(IEnumerable<T> entidades);
        public Task AdicionarVariosAsync(IEnumerable<T> entidades);
        public IEnumerable<T> BuscarTodos();
        public Task<IEnumerable<T>> BuscarTodosAsync();
    }
}
