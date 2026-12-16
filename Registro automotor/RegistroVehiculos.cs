using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registro_automotor
{
    class RegistroVehiculos
    {
        private List<Vehículo> vehiculos = new List<Vehículo>();

        public void AgregarVehiculo(Vehículo vehiculo)
        {
            vehiculos.Add(vehiculo);
        }

        public Vehículo BuscarVehiculoPorModelo(string modelo)
        {
            return vehiculos.Find(v => v.Modelo == modelo);
        }

        public double CalcularCostoTotalMantenimientoVehiculo(string modelo)
        {
            Vehículo vehiculo = BuscarVehiculoPorModelo(modelo);
            if (vehiculo != null)
            {
                return vehiculo.Calculodecostototal();
            }
            return 0;
        }

        public List<Vehículo> ObtenerListaVehiculos()
        {
            return vehiculos;
        }
    }
}
