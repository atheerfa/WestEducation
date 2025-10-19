namespace WestEducation.Domain;

public class DummyKommunikationService
{
    public void SkickaEpost(string mottagare, string ämne, string meddelande)
        => Console.WriteLine($"[EPOST] Till: {mottagare} | Ämne: {ämne}\n{meddelande}\n");

    public void SkickaChatt(string mottagare, string meddelande)
        => Console.WriteLine($"[CHATT] → {mottagare}: {meddelande}");
}
