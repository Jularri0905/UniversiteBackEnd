namespace UniversiteDomain.Entities;

public class IUniversiteUser
{
    long ? EtudiantId { get; set; }
    Etudiant? Etudiant { get; set; }
}