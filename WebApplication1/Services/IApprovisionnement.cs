using System.Collections.Generic;
using Models; 


public interface IApprovisionnementService
{
    void CreerApprovisionnement(Approvisionnement appro);
    List<Approvisionnement> ListerApprovisionnements();
}
