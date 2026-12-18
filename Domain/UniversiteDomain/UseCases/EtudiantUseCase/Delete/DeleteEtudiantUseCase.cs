using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;
using UniversiteDomain.Exceptions.EtudiantExceptions;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Delete;

public class DeleteEtudiantUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task ExecuteAsync(Etudiant etudiant)
    {
        ArgumentNullException.ThrowIfNull(etudiant);
        await ExecuteAsync(etudiant.Id);
    }

    public async Task ExecuteAsync(long id)
    {
        Etudiant etudiant = await CheckBusinessRules(id);
        await repositoryFactory.EtudiantRepository().DeleteAsync(etudiant);
        await repositoryFactory.SaveChangesAsync();
    }

    private async Task<Etudiant> CheckBusinessRules(long id)
    {
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        // On vérifie que l'étudiant existe bien en base
        List<Etudiant> existe = await repositoryFactory.EtudiantRepository()
            .FindByConditionAsync(e => e.Id.Equals(id));

        if (existe is not { Count: > 0 })
            throw new EtudiantNotFoundException($"L'étudiant avec l'ID {id} n'existe pas");

        return existe[0];
    }
}