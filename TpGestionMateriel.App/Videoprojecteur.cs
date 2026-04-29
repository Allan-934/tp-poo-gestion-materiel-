using System;

namespace TpGestionMateriel.App
{
    public class Videoprojecteur : Materiel
    {
        private int luminositeLumens;
        private bool cableHDMIInclus;

        public int LuminositeLumens
        {
            get { return luminositeLumens; }
            set { luminositeLumens = value; }
        }

        public bool CableHDMIInclus
        {
            get { return cableHDMIInclus; }
            set { cableHDMIInclus = value; }
        }

        public Videoprojecteur(string reference, string marque, string modele, string etat, int luminositeLumens, bool cableHDMIInclus)
            : base(reference, marque, modele, etat)
        {
            this.luminositeLumens = luminositeLumens;
            this.cableHDMIInclus = cableHDMIInclus;
        }

        public override int CalculerDureeMaxEmprunt()
        {
            return 7;
        }

        public override void AfficherInformations()
        {
            base.AfficherInformations();
            Console.WriteLine($"Luminosité (lumens): {luminositeLumens}, Câble HDMI inclus: {cableHDMIInclus}");
        }
    }
}