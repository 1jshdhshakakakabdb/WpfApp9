public class Kurs
{
    public string Nazwa { get; set; }     
    public decimal Wartosc { get; set; }   

    public override string ToString()
    {
        return $"{Nazwa} (kurs: {Wartosc})";
    }
}

public class Kupon
{
    public List<Kurs> Kursy { get; set; } = new();
    public decimal Stawka { get; set; }

    public decimal KursCalkowity
    {
        get
        {
            if (Kursy.Count == 0) return 0;
            decimal k = 1;
            foreach (var kurs in Kursy)
                k *= kurs.Wartosc;
            return k;
        }
    }

    public decimal PotencjalnaWygrana => Stawka * KursCalkowity;
}
