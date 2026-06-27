using System;

namespace ControlObrasConstruccion.Entidades
{
    public class ProyectoResidencial : Proyecto
    {
        public decimal Presupuesto { get; set; }

        public override decimal CalcularCosto()
        {
            return Presupuesto;
        }

        public override double CalcularAvance()
        {
            return 75;
        }
    }
}