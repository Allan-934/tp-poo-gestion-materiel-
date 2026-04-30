using System;
using System.Collections.Generic;

namespace TpGestionMateriel.App
{
    public class GestionMateriel
    {
        private List<Materiel> materiels;

        public List<Materiel> Materiels
        {
            get { return materiels; }
            set { materiels = value; }
        }

        public GestionMateriel()
        {
            materiels = new List<Materiel>();
        }

        public void AjouterMateriel(Materiel materiel)
        {
            materiels.Add(materiel);
        }

        public Materiel RechercherParReference(string reference)
        {
            return materiels.Find(m => m.Reference == reference);                
        }

        public bool EmprunterMateriel(string reference)
        {
            Materiel m = RechercherParReference(reference);
            if (m != null && m.Disponible)
            {
                m.Disponible = false;
                return true;
            }
            return false;
        }

        public bool RetournerMateriel(string reference, string nouvelEtat)
        {
            Materiel m = RechercherParReference(reference);
            if (m != null && !m.Disponible)
            {
                m.Disponible = true;
                m.Etat = nouvelEtat;
                return true;
            }
            return false;
        }

        public void AfficherMaterielsDisponibles()
        {
            foreach (var m in materiels)
            {
                if (m.Disponible)
                {
                    m.AfficherInformations();
                    Console.WriteLine();
                }
            }
        }

        public void AfficherTousLesMateriels()
        {
            foreach (var m in materiels)
            {
                m.AfficherInformations();
                Console.WriteLine();
            }
        }

        public int CalculerDureeMaxTotale()
        {
            int total = 0;
            foreach (var m in materiels)
            {
                total += m.CalculerDureeMaxEmprunt();
            }
            return total;
        }
    }
}