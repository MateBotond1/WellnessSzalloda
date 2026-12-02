using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace WellnessSzalloda
{
    public class Foglalas
    {
        public string VendegNev {  get; set; }
        public string SzobaTipus {  get; set; }
        public int EjszakakSzama {  get; set; }
        public int VendegekSzama { get; set; }
        public bool WellnessCsomag {  get; set; }
        
        public Foglalas(string sor)
        {
            string[] darabol=sor.Split(";");
            VendegNev=darabol[0];
            SzobaTipus=darabol[1];
            EjszakakSzama=int.Parse(darabol[2]);
            VendegekSzama=int.Parse((darabol[3]));
            WellnessCsomag=bool.Parse(darabol[4]);
        }
        public double FizetendoOsszeg()
        {
            int szobadij = 0;
            int wellnesscsomag = 0;
            double kedvezmeny = 1.0;
            
            if (SzobaTipus == "STANDARD") { szobadij = 22000*EjszakakSzama; }
            else { szobadij = 38000*EjszakakSzama; }
            if (WellnessCsomag == true) { wellnesscsomag = EjszakakSzama * VendegekSzama * 4500; }
            if (EjszakakSzama >= 5) { kedvezmeny = 0.9; }
            return (szobadij+wellnesscsomag)*kedvezmeny;
        }
        public override string ToString()
        {
            string wellness = "";
            if (WellnessCsomag == true) { wellness = "Wellnessel"; }
            else if (WellnessCsomag == false) { wellness = "Wellness nélkül"; }
            return $"{VendegNev} ({SzobaTipus}): {EjszakakSzama} éjszaka, {VendegekSzama} fő [{wellness}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
        
        
    }
}
