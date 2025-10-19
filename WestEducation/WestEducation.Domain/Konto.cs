namespace WestEducation.Domain;

public class Konto
{
    public string Anvandarnamn { get; set; } = "";
    public string Losenord { get; set; } = "";
    public Student Ägare { get; set; } = new();
}
