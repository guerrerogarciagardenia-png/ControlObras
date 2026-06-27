using System;

namespace ControlObrasConstruccion.Entidades
{
    public class ProyectoComercial : Proyecto
    {
        public decimal Presupuesto { get; set; }

        public override decimal CalcularCosto()
        {
            return Presupuesto * 1.10m;
        }

        public override double CalcularAvance()
        {
            return 60;
        }
    }
}