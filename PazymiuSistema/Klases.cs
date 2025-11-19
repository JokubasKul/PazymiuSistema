using System;

namespace PazymiuSistema
{
    
    public class Naudotojas
    {
        public string Id { get; set; }
        public string Vardas { get; set; }
        public string Pavarde { get; set; }
        public string Role { get; set; }
    }

    public class Studentas
    {
        public string StudentasId { get; set; }
        public string NaudotojasId { get; set; }
        public string Grupe { get; set; }
    }

    public class Dalykas
    {
        public string DalykasId { get; set; }
        public string NaudotojasId { get; set; }
        public string Grupe { get; set; }
        public string Pavadinimas { get; set; }
    }

    public class Pazymys
    {
        public string PazymysId { get; set; }
        public string StudentasId { get; set; }
        public string DalykasId { get; set; }
        public string Aprasymas { get; set; }
        public int Reiksme { get; set; }
    }

    public class StudentListItem
    {
        public string StudentasId { get; set; }
        public string Vardas { get; set; }
        public string Pavarde { get; set; }
    }
}
