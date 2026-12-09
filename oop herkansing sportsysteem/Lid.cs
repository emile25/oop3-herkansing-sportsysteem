public class Lid
{
    private string Nummer;
    private string Naam;

    public Lid(string nummer, string naam)
    {
        Nummer = nummer;
        Naam = naam;
    }

    public bool HeeftNummer(string nummer)
    {
        return Nummer == nummer;
    }
}