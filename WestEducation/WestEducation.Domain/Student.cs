namespace WestEducation.Domain;

public class Student : Person
{
    public List<Kurs> BokadeKurser { get; set; } = new();
    public List<OnDemandKurs> KöptaOnDemand { get; set; } = new();   // historik
    public List<string> Historik { get; set; } = new();               // logg
}
