namespace RestCountriesAPI.Models
{
    public class Countries
    {
        public Name Name { get; set; }
        public List<string> Capital { get; set; }
        public string Region { get; set; }
        public string Cca2 { get; set; }
        public Flags Flags { get; set; }   
    }

    public class Name
    {
        public string Common { get; set; }
        public string Official { get; set; }
    }

    public class Flags
    {
        public string Png { get; set; }
        public string Svg { get; set; }
    }
}
