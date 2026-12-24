using Common.Core.Base;

namespace Application.Commands.Migration
{
    /// <summary>
    /// Recorre ids de PokeAPI y guarda por bloques. Un id que falla se anota y no detiene al resto,
    /// y lo ya guardado se conserva, así que la importación se puede repetir para completarla.
    /// </summary>
    internal static class MigrationRunner
    {
        private const int BlockSize = 50;

        /// <param name="build">Devuelve null si el id ya estaba guardado.</param>
        public static async Task<MigrationResultDTO> RunAsync<T>(IEnumerable<int> ids, Func<int, Task<T?>> build,
            Func<List<T>, Task> save, CancellationToken cancellationToken) where T : class
        {
            var result = new MigrationResultDTO();
            var block = new List<(int Id, T Item)>();

            foreach (var id in ids)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    var item = await build(id);
                    if (item == null)
                        result.Skipped++;
                    else
                        block.Add((id, item));
                }
                catch (Exception ex)
                {
                    result.Failures.Add(new MigrationFailureDTO(id, ex.Message));
                }

                if (block.Count >= BlockSize)
                    await SaveBlockAsync(block, save, result);
            }
            await SaveBlockAsync(block, save, result);

            result.Succeeded = result.Failures.Count == 0;
            result.Message = $"Creados: {result.Created}, ya existentes: {result.Skipped}, fallidos: {result.Failures.Count}";
            return result;
        }

        public static IEnumerable<int> Range(int from, int to)
        {
            for (int id = from; id <= to; id++)
                yield return id;
        }

        /// <summary>Guarda y deja de rastrear las entidades, para que un bloque no afecte al siguiente.</summary>
        public static async Task AddBlockAsync<T>(this IRepositoryBase<T> repository, List<T> entities) where T : EntityBase
        {
            try
            {
                await repository.AddRangeAsync(entities);
            }
            finally
            {
                foreach (var entity in entities)
                    repository.Detach(entity);
            }
        }

        private static async Task SaveBlockAsync<T>(List<(int Id, T Item)> block, Func<List<T>, Task> save, MigrationResultDTO result)
        {
            if (block.Count == 0)
                return;
            try
            {
                await save(block.Select(x => x.Item).ToList());
                result.Created += block.Count;
            }
            catch (Exception ex)
            {
                var reason = $"No se pudo guardar el bloque: {ex.GetBaseException().Message}";
                result.Failures.AddRange(block.Select(x => new MigrationFailureDTO(x.Id, reason)));
            }
            block.Clear();
        }
    }
}
