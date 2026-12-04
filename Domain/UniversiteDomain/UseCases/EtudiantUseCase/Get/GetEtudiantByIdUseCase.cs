using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.Entities;

namespace UniversiteDomain.UseCases.EtudiantUseCases.Get;

public class GetEtudiantByIdUseCase(IRepositoryFactory repositoryFactory)
{
    public async Task<Etudiant?> ExecuteAsync(long idEtudiant)
    {
        await CheckBusinessRules();
        
        // On utilise FindByConditionAsync comme dans CreateEtudiantUseCase
        List<Etudiant> etudiants = await repositoryFactory.EtudiantRepository().FindByConditionAsync(e => e.Id == idEtudiant);
        
        // Si aucun étudiant n'est trouvé, on renvoie null (le contrôleur renverra NotFound())
        if (etudiants is not { Count: > 0 }) return null;
        
        return etudiants[0];
    }

    private async Task CheckBusinessRules()
    {
        ArgumentNullException.ThrowIfNull(repositoryFactory);
        ArgumentNullException.ThrowIfNull(repositoryFactory.EtudiantRepository());
        await Task.CompletedTask;
    }
}