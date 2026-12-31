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

        // Letar efter spelningar i en stad
        public List<Gig> SearchByCity(string city)
        {
            List<Gig> result = new List<Gig>();
            string searchCity = city.ToLower();

            foreach (Gig gig in gigs)
            {
                if (gig.City.ToLower() == searchCity)
                {
                    result.Add(gig);
                }
            }

            return result;
        }

        // Hittar den närmaste kommande spelningen, null om ingen finns
        public Gig? FindNextGig()
        {
            Gig? nextGig = null;

            foreach (Gig gig in gigs)
            {
                // Hoppar över spelningar som redan har varit
                if (gig.Date >= DateTime.Today)
                {
                    if (nextGig == null || gig.Date < nextGig.Date)
                    {
                        nextGig = gig;
                    }
                }
            }

            return nextGig;
        }

        // Räknar dagar kvar till en spelning, 0 om den är idag
        public int GetDaysLeft(Gig gig)
        {
            return (gig.Date - DateTime.Today).Days;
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
