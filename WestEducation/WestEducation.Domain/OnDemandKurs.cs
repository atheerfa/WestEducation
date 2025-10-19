namespace WestEducation.Domain;

public class OnDemandKurs
{
    public string Kursnummer { get; set; } = "";
    public string Titel { get; set; } = "";
    public string UtvecklingsOmrade { get; set; } = "";
    public string Beskrivning { get; set; } = "";
    public decimal Pris { get; set; }
    public bool IngårIAbonnemang { get; set; }
    public List<string> Förhandsvisning { get; set; } = new();

    public string ToDisplayString()
        => $"[OD-{Kursnummer}] {Titel} – {UtvecklingsOmrade} – {(IngårIAbonnemang ? "Ingår i abonnemang" : $"{Pris:C}")}";
}
