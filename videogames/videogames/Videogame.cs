internal class Videogame
{
        public string Cim { get; set; }
        public string Mufaj { get; set; }
        public DateTime KiadasDatum { get; set; }
        public int AktivJatekosok { get; set; }
        public float Ertekeles { get; set; }
        public override string ToString() =>
            $"\t{Cim} ({Mufaj})\n" +
            $"\tKiadás dátuma: {KiadasDatum:yyyy. MM. dd.}\n" +
            $"\tAktív játékosok: {AktivJatekosok:N0} fő\n" +
            $"\tÉrtékelés: {Ertekeles:0.0}/5.0";
}
