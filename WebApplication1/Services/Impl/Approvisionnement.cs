using System.Collections.Generic;
using Models;

namespace Services
{
    public class ApprovisionnementService : Data.IApprovisionnementService
    {
        private List<Approvisionnement> approvisionnements = new List<Approvisionnement>();

        public void CreerApprovisionnement(Approvisionnement appro)
        {
            appro.Reference = "APP-" + (approvisionnements.Count + 1).ToString("0000");
            approvisionnements.Add(appro);
        }

        public List<Approvisionnement> ListerApprovisionnements()
        {
            return approvisionnements;
        }
    }
}
