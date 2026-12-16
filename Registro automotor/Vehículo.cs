using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Registro_automotor
{
    class Vehículo
    {
        public string Modelo { get; set; }
        public string Año_fabricacion { get; set; }
        public double CostoAdquisicion { get; set; }
        public List<double> GastosMantenimiento { get; set; }

        public Vehículo(string modelo, string año_fabricacion, double costoAdquisicion)
        {
            Modelo = modelo;
            Año_fabricacion = año_fabricacion;
            CostoAdquisicion = costoAdquisicion;
            GastosMantenimiento = new List<double>();
        }

        public double Calculodecostototal()
        {
            double costoTotalMantenimiento = 0;
            foreach (var gasto in GastosMantenimiento)
            {
                costoTotalMantenimiento += gasto;
            }
            return costoTotalMantenimiento;
        }
    }
}