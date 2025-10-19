namespace WestEducation.Domain;

public class Larare : Person
{
    public string Kunskapsomrade { get; set; } = "";
    public List<Kurs> AnsvarigaKurser { get; } = new();
}
