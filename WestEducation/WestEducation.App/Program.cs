using WestEducation.Domain;

namespace WestEducation.App;

internal class Program
{
    static List<Larare> larare = new();
    static List<Student> studenter = new();
    static List<Kurs> kurser = new();
    static List<OnDemandKurs> onDemand = new();
    static List<Konto> konton = new();

    static DummyKommunikationService comm = new();
    static Konto? inloggad = null;
    static bool isAdmin = false;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Seed();

        while (true)
        {
            Console.Clear();

            // header
            Console.ForegroundColor = ConsoleColor.Cyan;
            var title = "WestCoast Education";
            Console.WriteLine(title.PadLeft((Console.WindowWidth + title.Length) / 2));
            Console.ResetColor();
            Console.WriteLine();

            if (inloggad is null)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                var status = "Ej inloggad";
                Console.WriteLine(status.PadLeft((Console.WindowWidth + status.Length) / 2));
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                var status = $"Inloggad: {inloggad.Anvandarnamn}" + (isAdmin ? " (Admin)" : "");
                Console.WriteLine(status.PadLeft((Console.WindowWidth + status.Length) / 2));
            }
            Console.ResetColor();
            Console.WriteLine();

            // meny
            var menu = new List<(string Label, string Code)>();
            menu.Add(("Lista kurser", "LIST"));
            menu.Add(("Ställ din fråga", "ASK"));
            menu.Add(("On-Demand kurser", "OD"));

            if (inloggad != null) menu.Add(("Visa rekommendationer", "RECS"));
            if (inloggad != null) menu.Add(("Boka kurs", "BOOK"));

            if (isAdmin)
            {
                menu.Add(("Lägg till kurs", "ADD_COURSE"));
                menu.Add(("Ta bort kurs", "DEL_COURSE"));
                menu.Add(("Ändra kursschema", "EDIT_SCHEDULE"));
                menu.Add(("Lägg till student", "ADD_STUDENT"));
                menu.Add(("Matcha lärare till kurs", "MATCH_TEACH"));
                menu.Add(("Spara/Läs kurser (JSON)", "SAVE_LOAD"));
                menu.Add(("Kör utskick: startmejl/inställning", "RUN_MAIL"));
            }

            // konto
            menu.Add((inloggad is null ? "Registrera konto" : "Logga ut", inloggad is null ? "REGISTER" : "LOGOUT"));
            if (inloggad is null) menu.Add(("Logga in", "LOGIN"));

            // avsluta
            menu.Add(("Avsluta", "EXIT"));

            Console.ForegroundColor = ConsoleColor.Green;
            for (int i = 0; i < menu.Count; i++)
            {
                var line = $"{i + 1}) {menu[i].Label}";
                Console.WriteLine(line.PadLeft((Console.WindowWidth + line.Length) / 2));
            }
            Console.ResetColor();

            Console.Write("\nVal: ");
            var input = Console.ReadLine();
            if (!int.TryParse(input, out var choiceNum) || choiceNum < 1 || choiceNum > menu.Count)
            {
                Paus("Ogiltigt val.");
                continue;
            }

            var code = menu[choiceNum - 1].Code;

            // router
            switch (code)
            {
                case "LIST": ListaKurser(); break;
                case "ASK": StallFraga(); break;
                case "OD": OnDemandMeny(); break;
                case "RECS":
                    if (inloggad is null) { Paus("Du måste vara inloggad."); break; }
                    VisaRekommendationer();
                    break;
                case "BOOK":
                    if (inloggad is null) { Paus("Du måste vara inloggad."); break; }
                    Boka();
                    break;

                case "ADD_COURSE":
                    if (!isAdmin) { Paus("Endast admin."); break; }
                    LäggTillKurs();
                    break;
                case "DEL_COURSE":
                    if (!isAdmin) { Paus("Endast admin."); break; }
                    TaBortKurs();
                    break;
                case "EDIT_SCHEDULE":
                    if (!isAdmin) { Paus("Endast admin."); break; }
                    AndraKursschema();
                    break;
                case "ADD_STUDENT":
                    if (!isAdmin) { Paus("Endast admin."); break; }
                    LäggTillStudent();
                    break;
                case "MATCH_TEACH":
                    if (!isAdmin) { Paus("Endast admin."); break; }
                    MatchaLarare();
                    break;
                case "SAVE_LOAD":
                    if (!isAdmin) { Paus("Endast admin."); break; }
                    SparaLäsa();
                    break;
                case "RUN_MAIL":
                    if (!isAdmin) { Paus("Endast admin."); break; }
                    KörUtskick();
                    break;

                case "REGISTER":
                    if (inloggad is not null) { Paus("Logga ut först."); break; }
                    RegistreraKonto();
                    break;
                case "LOGIN":
                    if (inloggad is not null) { Paus("Redan inloggad."); break; }
                    LoggaIn();
                    break;
                case "LOGOUT":
                    if (inloggad is null) { Paus("Ingen inloggad."); break; }
                    LoggaUt();
                    break;

                case "EXIT": return;
                default: Paus("Ogiltigt val."); break;
            }
        }
    }

    // metoder
    static void Seed()
    {
        var a = new Larare { Fornamn = "Anna", Efternamn = "Lind", Telefon = "+46-70-1112233", Personnummer = "750101-1234", Adress = "Kustvägen 1", Postnummer = "41101", Ort = "Göteborg", Kunskapsomrade = "Webb & .NET" };
        var b = new Larare { Fornamn = "Bo", Efternamn = "Sjögren", Telefon = "+46-70-5556677", Personnummer = "700202-5678", Adress = "Hamnallén 5", Postnummer = "41102", Ort = "Göteborg", Kunskapsomrade = "Systemutveckling" };
        larare.AddRange(new[] { a, b });

        var s1 = new Student { Fornamn = "Erik", Efternamn = "Johansson", Telefon = "+46-70-1234567", Personnummer = "990404-1111", Adress = "Stadsgatan 10", Postnummer = "41110", Ort = "Göteborg" };
        var s2 = new Student { Fornamn = "Johan", Efternamn = "Eriksson", Telefon = "+46-72-2345678", Personnummer = "010203-2222", Adress = "Parkvägen 2", Postnummer = "41120", Ort = "Göteborg" };
        studenter.AddRange(new[] { s1, s2 });

        var c1 = new Kurs { Kursnummer = "123", Titel = "Web API med ASP.NET", LangdVeckor = 4, Startdatum = DateTime.Today.AddDays(15), Slutdatum = DateTime.Today.AddDays(15 + 25), Leverans = Leveranssatt.Distans, Kategori = "Backend", Larare = a };
        var c2 = new Kurs { Kursnummer = "124", Titel = ".NET & C# Grund", LangdVeckor = 5, Startdatum = DateTime.Today.AddDays(50), Slutdatum = DateTime.Today.AddDays(50 + 30), Leverans = Leveranssatt.Klassrum, Kategori = "Backend", Larare = a };
        var c3 = new Kurs { Kursnummer = "125", Titel = "React & TypeScript", LangdVeckor = 4, Startdatum = DateTime.Today.AddDays(22), Slutdatum = DateTime.Today.AddDays(22 + 23), Leverans = Leveranssatt.Distans, Kategori = "Frontend", Larare = b };
        a.AnsvarigaKurser.AddRange(new[] { c1, c2 }); b.AnsvarigaKurser.Add(c3);
        kurser.AddRange(new[] { c1, c2, c3 });

        onDemand.Add(new OnDemandKurs { Kursnummer = "01", Titel = "Git & GitHub", UtvecklingsOmrade = "DevOps", Pris = 199, IngårIAbonnemang = false, Förhandsvisning = { "https://exempel.com/DevOps" } });
        onDemand.Add(new OnDemandKurs { Kursnummer = "02", Titel = "Docker Basics", UtvecklingsOmrade = "DevOps", Pris = 0, IngårIAbonnemang = true, Förhandsvisning = { "https://exempel.com/DevOps2" } });
        onDemand.Add(new OnDemandKurs { Kursnummer = "03", Titel = "C# Async Patterns", UtvecklingsOmrade = "Backend", Pris = 299, IngårIAbonnemang = false, Förhandsvisning = { "https://exempel.com/BackEnd" } });
    }

    static void ListaKurser()
    {
        Console.Clear();
        Console.WriteLine("=== Kurser ===");
        foreach (var k in kurser) Console.WriteLine(k.ToDisplayString());
        Paus();
    }

    static void LäggTillKurs()
    {
        Console.Clear();
        var k = new Kurs();
        Console.Write("Kursnummer: "); k.Kursnummer = Console.ReadLine() ?? "";
        Console.Write("Titel: "); k.Titel = Console.ReadLine() ?? "";
        k.LangdVeckor = 4;
        k.Startdatum = DateTime.Today.AddDays(30);
        k.Slutdatum = k.Startdatum.AddDays(25);
        k.Leverans = Leveranssatt.Distans;
        k.Kategori = "Övrigt";
        var l = larare.FirstOrDefault();
        if (l is null) { Paus("Lägg till lärare i Seed()."); return; }
        k.Larare = l; l.AnsvarigaKurser.Add(k);
        kurser.Add(k);
        Paus("Kurs tillagd.");
    }

    static void TaBortKurs()
    {
        Console.Clear();
        Console.Write("Ange kursnummer att ta bort: ");
        var nr = Console.ReadLine() ?? "";
        var kurs = kurser.FirstOrDefault(x => x.Kursnummer.Equals(nr, StringComparison.OrdinalIgnoreCase));
        if (kurs is null) { Paus("Kurs hittades ej."); return; }
        kurser.Remove(kurs);
        kurs.Larare.AnsvarigaKurser.Remove(kurs);
        Paus("Kurs borttagen.");
    }

    static void AndraKursschema()
    {
        Console.Clear();
        Console.Write("Kursnummer: ");
        var nr = Console.ReadLine() ?? "";
        var kurs = kurser.FirstOrDefault(x => x.Kursnummer.Equals(nr, StringComparison.OrdinalIgnoreCase));
        if (kurs is null) { Paus("Kurs hittades ej."); return; }

        Console.Write($"Nytt startdatum ({kurs.Startdatum:yyyy-MM-dd}): ");
        if (DateTime.TryParse(Console.ReadLine(), out var start)) kurs.Startdatum = start;
        Console.Write($"Nytt slutdatum ({kurs.Slutdatum:yyyy-MM-dd}): ");
        if (DateTime.TryParse(Console.ReadLine(), out var slut)) kurs.Slutdatum = slut;
        Paus("Kursens schema uppdaterat.");
    }

    static void LäggTillStudent()
    {
        Console.Clear();
        var s = new Student();
        Console.Write("Förnamn: "); s.Fornamn = Console.ReadLine() ?? "";
        Console.Write("Efternamn: "); s.Efternamn = Console.ReadLine() ?? "";
        Console.Write("Personnummer: "); s.Personnummer = Console.ReadLine() ?? "";
        s.Telefon = ""; s.Adress = ""; s.Postnummer = ""; s.Ort = "";
        studenter.Add(s);
        Paus("Student tillagd.");
    }

    static void MatchaLarare()
    {
        Console.Clear();
        Console.Write("Kursnummer: "); var nr = Console.ReadLine() ?? "";
        var kurs = kurser.FirstOrDefault(x => x.Kursnummer.Equals(nr, StringComparison.OrdinalIgnoreCase));
        if (kurs is null) { Paus("Kurs saknas."); return; }

        Console.Write("Lärarens personnummer: "); var pnr = Console.ReadLine() ?? "";
        var l = larare.FirstOrDefault(x => x.Personnummer == pnr);
        if (l is null) { Paus("Lärare saknas."); return; }

        kurs.Larare.AnsvarigaKurser.Remove(kurs);
        kurs.Larare = l;
        l.AnsvarigaKurser.Add(kurs);
        Paus("Lärare matchad.");
    }

    static void Boka()
    {
        Console.Clear();
        if (inloggad is null) { Paus("Du måste vara inloggad."); return; }

        Console.Write("Kursnummer: "); var nr = Console.ReadLine() ?? "";
        var k = kurser.FirstOrDefault(x => x.Kursnummer.Equals(nr, StringComparison.OrdinalIgnoreCase));
        if (k is null) { Paus("Kurs saknas."); return; }

        var s = inloggad.Ägare;
        k.AnmalStudent(s);
        s.BokadeKurser.Add(k);
        s.Historik.Add($"{DateTime.Now:yyyy-MM-dd}: Bokad {k.Titel}");
        comm.SkickaEpost(
            $"{s.Fornamn} {s.Efternamn}",
            $"Bekräftelse & betalning – {k.Titel}",
            $"Hej {s.Fornamn}!\n\n" +
            $"Du är nu anmäld till {k.Titel} ({k.Kursnummer}).\n" +
            $"Kursen startar {k.Startdatum:yyyy-MM-dd}.\n\n" +
            $"Betalningsuppgifter: Bankgiro 123-4567, märk betalningen med ditt personnummer.\n" +
            $"Välkommen till kursen! Du får mer information via mejl inför start.\n"
        );
        Paus("Bokad.");
    }

    static void SparaLäsa()
    {
        Console.Clear();
        var path = Path.Combine(AppContext.BaseDirectory, "data", "kurser.json");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        Data.SparaKurser(path, kurser);
        Console.WriteLine($"Sparat till: {path}");
        var inlästa = Data.LasaKurser(path);
        Console.WriteLine("\nInlästa:");
        foreach (var k in inlästa) Console.WriteLine(k.ToDisplayString());
        Paus();
    }

    static void RegistreraKonto()
    {
        Console.Clear();
        Console.WriteLine("=== Registrera konto ===");
        Console.Write("Studentens personnummer: "); var pnr = Console.ReadLine() ?? "";
        var s = studenter.FirstOrDefault(x => x.Personnummer == pnr);
        if (s is null) { Paus("Student saknas."); return; }
        Console.Write("Användarnamn: "); var u = Console.ReadLine() ?? "";
        Console.Write("Lösenord: "); var p = Console.ReadLine() ?? "";
        var k = new Konto { Anvandarnamn = u, Losenord = p, Ägare = s };
        konton.Add(k); inloggad = k; isAdmin = false;
        Paus("Konto registrerat och inloggad.");
    }

    static void LoggaIn()
    {
        Console.Clear();
        Console.WriteLine("=== Logga in ===");
        Console.Write("Användarnamn: "); var u = Console.ReadLine() ?? "";
        Console.Write("Lösenord: "); var p = Console.ReadLine() ?? "";

        if (u == "admin" && p == "admin")
        {
            isAdmin = true;
            inloggad = new Konto { Anvandarnamn = "admin" };
            Paus("Inloggad som administratör.");
            return;
        }

        inloggad = konton.FirstOrDefault(x => x.Anvandarnamn == u && x.Losenord == p);
        isAdmin = false;
        Paus(inloggad is null ? "Fel uppgifter." : "Inloggad.");
    }

    static void LoggaUt()
    {
        inloggad = null;
        isAdmin = false;
        Paus("Utloggad.");
    }

    static void StallFraga()
    {
        Console.Clear();
        if (inloggad is null) { Paus("Logga in först."); return; }
        Console.Write("Kursnummer: "); var nr = Console.ReadLine() ?? "";
        var k = kurser.FirstOrDefault(x => x.Kursnummer.Equals(nr, StringComparison.OrdinalIgnoreCase));
        if (k is null) { Paus("Kurs saknas."); return; }
        Console.Write("Din fråga: "); var q = Console.ReadLine() ?? "";
        k.StällFråga(inloggad.Ägare, q);
        comm.SkickaChatt($"{k.Larare.Fornamn} {k.Larare.Efternamn}", $"Fråga från {inloggad.Ägare.Fornamn}: {q}");
        Paus("Fråga skickad.");
    }

    static void KörUtskick()
    {
        Console.Clear();
        var idag = DateTime.Today;
        foreach (var k in kurser)
        {
            var dagar = (k.Startdatum.Date - idag).TotalDays;

            if (dagar >= 13 && dagar <= 14 && !k.Installd)
                foreach (var s in k.Studenter)
                    comm.SkickaEpost($"{s.Fornamn} {s.Efternamn}", $"Startinfo – {k.Titel}", $"Kursen startar {k.Startdatum:yyyy-MM-dd}.");

            if (dagar <= 21 && !k.Installd && k.Studenter.Count <= 5)
            {
                k.Installd = true;
                foreach (var s in k.Studenter)
                {
                    comm.SkickaEpost($"{s.Fornamn} {s.Efternamn}", $"Inställd – {k.Titel}", $"Tyvärr är {k.Titel} inställd. Återbetalning/ombokning hanteras.");
                    s.Historik.Add($"{DateTime.Now:yyyy-MM-dd}: {k.Titel} inställd");
                }
                comm.SkickaEpost($"{k.Larare.Fornamn} {k.Larare.Efternamn}", $"Inställd – {k.Titel}", $"Kursen har ställts in p.g.a. få deltagare.");
            }
        }
        Paus("Utskick/regelverk körda.");
    }

    static void OnDemandMeny()
    {
        Console.Clear();
        Console.WriteLine("=== On-Demand ===");
        Console.WriteLine("1) Lista (grupperat)");
        Console.WriteLine("2) Köp kurs (kräver konto)");
        Console.Write("Val: ");
        var v = Console.ReadLine();
        if (v == "1")
        {
            var grupper = onDemand.GroupBy(x => x.UtvecklingsOmrade);
            foreach (var g in grupper)
            {
                Console.WriteLine($"\n[{g.Key}]");
                foreach (var c in g)
                {
                    Console.WriteLine("  " + c.ToDisplayString());
                    Console.WriteLine("    Preview: " + string.Join(", ", c.Förhandsvisning.Take(1)));
                }
            }
            Paus();
        }
        else if (v == "2")
        {
            if (inloggad is null) { Paus("Logga in först."); return; }
            Console.Write("On-Demand kursnummer: "); var nr = Console.ReadLine() ?? "";
            var od = onDemand.FirstOrDefault(x => x.Kursnummer.Equals(nr, StringComparison.OrdinalIgnoreCase));
            if (od is null) { Paus("Kurs saknas."); return; }
            inloggad.Ägare.KöptaOnDemand.Add(od);
            inloggad.Ägare.Historik.Add($"{DateTime.Now:yyyy-MM-dd}: Köpt OD {od.Titel}");
            comm.SkickaEpost($"{inloggad.Ägare.Fornamn} {inloggad.Ägare.Fornamn}", $"Köp – {od.Titel}", $"Tack för ditt köp av {od.Titel}.");
            Paus("Köpt.");
        }
    }

    static void VisaRekommendationer()
    {
        Console.Clear();
        if (inloggad is null) { Paus("Logga in först."); return; }
        var s = inloggad.Ägare;

        var kat = new HashSet<string?>(s.BokadeKurser.Select(k => k.Kategori));
        foreach (var od in s.KöptaOnDemand) kat.Add(od.UtvecklingsOmrade);

        var rekommendationer = kurser
            .Where(k => !s.BokadeKurser.Contains(k) && kat.Contains(k.Kategori))
            .Take(5)
            .ToList();

        Console.WriteLine("=== Rekommendationer ===");
        if (rekommendationer.Count == 0) Console.WriteLine("Inga förslag ännu.");
        foreach (var k in rekommendationer) Console.WriteLine("- " + k.ToDisplayString());
        Paus();
    }

    static void Paus(string? msg = null)
    {
        if (!string.IsNullOrWhiteSpace(msg)) Console.WriteLine(msg);
        Console.WriteLine("\nTryck valfri tangent...");
        Console.ReadKey();
    }
}
