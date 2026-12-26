using UnityEngine;

// Tamil Nadu names and places used for random generation.
public static class TNData
{
    public static readonly string[] Cities =
    {
        "Madurai", "Coimbatore", "Chennai", "Tiruchirappalli", "Salem", "Tirunelveli",
        "Thanjavur", "Vellore", "Erode", "Kanyakumari", "Dindigul", "Pudukkottai"
    };

    public static readonly string[] Villages =
    {
        "Veerapandi", "Sirukudi", "Pattukkottai", "Kottaipatti", "Melur",
        "Sendhamangalam", "Thirumangalam", "Uthangarai"
    };

    static readonly string[] Mascots = { "Veeran", "Puli", "Yaanai", "Sinham", "Kaalai", "Murasu", "Sooravali", "Mayil" };
    static readonly string[] FirstNames = { "Arun", "Karthik", "Murugan", "Selvam", "Vetri", "Ravi", "Senthil", "Prakash", "Muthu", "Kannan", "Dinesh", "Vignesh", "Surya", "Hari", "Manoj" };
    static readonly string[] Surnames = { "Pandian", "Chezhian", "Thevar", "Gounder", "Naicker", "Mudaliar", "Sivan", "Raja", "Velu", "Pillai" };

    public static string Pick(string[] options) => options[Random.Range(0, options.Length)];
    public static string RandomPersonName() => Pick(FirstNames) + " " + Pick(Surnames);
    public static string RandomMascot() => Pick(Mascots);
    public static string RandomVillage() => Pick(Villages);
}
