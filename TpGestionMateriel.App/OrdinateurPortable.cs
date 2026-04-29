using System;

namespace TpGestionMateriel.App
{
    public class OrdinateurPortable : Materiel
    {
        private int ramGo;
        private bool possedeChargeur;

        public int RamGo
        {
            get { return ramGo; }
            set { ramGo = value; }
        }

        public bool PossedeChargeur
        {
            get { return possedeChargeur; }
            set { possedeChargeur = value; }
        }

        public OrdinateurPortable(string reference, string marque, string modele, string etat, int ramGo, bool possedeChargeur)
            : base(reference, marque, modele, etat)
        {
            this.ramGo = ramGo;
            this.possedeChargeur = possedeChargeur;
        }

        public override int CalculerDureeMaxEmprunt()
        {
            return 30;
        }

        public override void AfficherInformations()
        {
            base.AfficherInformations();
            Console.WriteLine($"RAM (Go): {ramGo}, Possède chargeur: {possedeChargeur}");
        }
    }
}