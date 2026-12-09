namespace oop_herkansing_sportsysteem
{
    public class Sportles
    {
        private string Titel;

        public Sportles(string titel)
        {
            Titel = titel;
        }

        public string GeefTitel()
        {
            return Titel;
        }
    }
}