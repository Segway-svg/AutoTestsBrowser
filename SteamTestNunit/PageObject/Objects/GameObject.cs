namespace SteamTestNunit.PageObject.Objects
{
    public static class GameObject
    {
        public static string filterPageGamePrice { get; set; }
        public static string mainPageGamePrice { get; set; }
        public static string filterPageGameName { get; set; }
        public static string mainPageGameName { get; set; }

        public static string filterPageGameReleaseDate { get; set; }
        public static string mainPageGameReleaseDate { get; set; }

        public static bool CompareFilterAndMainGameInfo()
        {
            if (filterPageGameName == mainPageGameName &&
                filterPageGamePrice == mainPageGamePrice &&
                filterPageGameReleaseDate == mainPageGameReleaseDate)
                return true;

            return false;
        }
    }
}
