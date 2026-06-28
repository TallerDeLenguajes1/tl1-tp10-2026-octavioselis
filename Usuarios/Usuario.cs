namespace EspacioUsuario{

    public class Geografia{
        public double Lat{get;set;}
        public double Lng{get;set}
    }
    public class Direccion{
        public string Street{get;set}
        public string Suite {get;set}
        public string City{get;set}
        public string Zipcode{get;set} 
        public Geografia Geo{get;set;}
    }
    public class Compania{
        public string Name{get;set;}
        public string CatchPhrase{get;set}
        public string Bs{get;set;}
    }
    public class Usuario{
        public int Id{get;set;}
        public string Name{get;set;}
        public string Username{get;set;}
        public string Email{get;set}
        public Direccion Address{get;set;}
        public string Phone{get;set;}
        public string Website{get;set;}
        public Compania Company{get;set}
    }
}