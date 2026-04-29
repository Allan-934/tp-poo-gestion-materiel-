using System;

namespace TpGestionMateriel.App
{
    public class Tablette : Materiel
    {
        private double tailleEcran;
        private bool estTactile;

        public double TailleEcran
        {
            get { return tailleEcran; }
            set { tailleEcran = value; }
        }

        public bool EstTactile
        {
            get { return estTactile; }
            set { estTactile = value; }
        }

        public Tablette(string reference, string marque, string modele, string etat, double tailleEcran, bool estTactile)
            : base(reference, marque, modele, etat)
        {
            this.tailleEcran = tailleEcran;
            this.estTactile = estTactile;
        }

        public override int CalculerDureeMaxEmprunt()
        {
            return 14;
        }

        public override void AfficherInformations()
        {
            base.AfficherInformations();
            Console.WriteLine($"Taille écran: {tailleEcran}, Est tactile: {estTactile}");
        }
    }
}