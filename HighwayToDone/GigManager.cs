namespace HighwayToDone
{
    // Håller ordning på alla spelningar
    public class GigManager
    {
        private List<Gig> gigs = new List<Gig>();

        // Lägger till en spelning och ger den ett nummer
        public void AddGig(Gig gig)
        {
            gig.Id = GetNextId();
            gigs.Add(gig);
        }

        // Letar upp en spelning, null om numret inte finns
        public Gig? FindGig(int id)
        {
            foreach (Gig gig in gigs)
            {
                if (gig.Id == id)
                {
                    return gig;
                }
            }
            return null;
        }

        // Tar bort en spelning, false om numret inte finns
        public bool RemoveGig(int id)
        {
            Gig? gig = FindGig(id);
            if (gig == null)
            {
                return false;
            }
            gigs.Remove(gig);
            return true;
        }

        // Alla spelningar, används när vi visar listan och sparar till fil
        public List<Gig> GetAllGigs()
        {
            return gigs;
        }

        // Lägger in spelningarna från filen, de behåller sina nummer
        public void SetGigs(List<Gig> loadedGigs)
        {
            gigs = loadedGigs;
        }

        // Hämtar andra spelningar som är samma dag
        public List<Gig> FindConflicts(Gig newGig)
        {
            List<Gig> result = new List<Gig>();
            foreach (Gig gig in gigs)
            {
                // En spelning krockar inte med sig själv
                if (gig.Date == newGig.Date && gig.Id != newGig.Id)
                {
                    result.Add(gig);
                }
            }
            return result;
        }

        // Högsta numret plus ett
        private int GetNextId()
        {
            int highest = 0;
            foreach (Gig gig in gigs)
            {
                if (gig.Id > highest)
                {
                    highest = gig.Id;
                }
            }
            return highest + 1;
        }
    }
}
