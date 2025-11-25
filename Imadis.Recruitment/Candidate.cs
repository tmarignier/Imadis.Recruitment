namespace Imadis.Recruitment;

public class Candidate
{
    public string Firstname { get; set; }
    public string Lastname { get; set; }

    public Candidate(string firstname, string lastname)
    {
        Firstname = firstname;
        Lastname = lastname;
    }

    public string GetFullName()
    {
        return $"{Firstname} {Lastname}";
    }
}
