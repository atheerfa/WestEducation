namespace WestEducation.Domain;

public enum Leveranssatt { Klassrum, Distans }

public class Kurs
{
    public string Kursnummer { get; set; } = "";
    public string Titel { get; set; } = "";
    public int LangdVeckor { get; set; }
    public DateTime Startdatum { get; set; }
    public DateTime Slutdatum { get; set; }
    public Leveranssatt Leverans { get; set; }
    public string? Kategori { get; set; }

    public Larare Larare { get; set; } = new();
    public List<Student> Studenter { get; } = new();
    public bool Installd { get; set; }

    // fråga lärare
    public List<string> FragorTillLarare { get; } = new();
    public void StällFråga(Student s, string text)
        => FragorTillLarare.Add($"{DateTime.Now:yyyy-MM-dd HH:mm} {s.Fornamn} {s.Efternamn}: {text}");

    public void AnmalStudent(Student s)
    {
        if (Installd) return;
        if (!Studenter.Any(x => x.Personnummer == s.Personnummer))
            Studenter.Add(s);
    }

    public string ToDisplayString()
    {
        var mode = Leverans == Leveranssatt.Klassrum ? "Klassrum" : "Distans";
        return $"[{Kursnummer}] {Titel} – {mode} – {Startdatum:yyyy-MM-dd}→{Slutdatum:yyyy-MM-dd} – Lärare: {Larare.Fornamn} {Larare.Efternamn} – Deltagare: {Studenter.Count}" + (Installd ? " (INSTÄLLD)" : "");
    }
}
