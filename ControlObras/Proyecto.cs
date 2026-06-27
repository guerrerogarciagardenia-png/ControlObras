using System;

namespace ControlObrasConstruccion.Entidades
{
    public abstract class Proyecto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public bool TieneFinanciamiento { get; set; }

        // Constructor vacío
        public Proyecto()
        {
        }

        // Constructor con parámetros
        public Proyecto(string codigo, bool tieneFinanciamiento)
        {
            Codigo = codigo;
            TieneFinanciamiento = tieneFinanciamiento;
        }

        // Método abstracto
        public abstract decimal CalcularCosto();

        // Método virtual
        public virtual double CalcularAvance()
        {
            return 0;
        }

        // Método normal
        public void RegistrarAvance()
        {
            Console.WriteLine("Avance registrado");
        }

        // Destructor
        ~Proyecto()
        {
            CerrarObra();
        }

        private void CerrarObra()
        {
            Console.WriteLine("Proyecto cerrado");
        }
    }
}