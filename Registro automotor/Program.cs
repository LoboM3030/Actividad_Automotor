using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Registro_automotor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int seleccion;
            RegistroVehiculos registro = new RegistroVehiculos();
            do
            {
                Console.WriteLine("Registro Automotor");
                Console.WriteLine("1) Agregar vehiculo");
                Console.WriteLine("2) Ver Lista de vehiculos ingresados");
                Console.WriteLine("3) Buscar Vehiculo por modelo");
                Console.WriteLine("4) Calcular el costo total de mantenimiento de un vehículo específico");
                Console.WriteLine("5) Salir");

                Console.Write("Selecciona qué deseas realizar: ");

                if (int.TryParse(Console.ReadLine(), out seleccion))
                {

                    switch (seleccion)
                    {
                        case 1:
                            Console.Write("Modelo del vehículo: ");
                            string modelo = Console.ReadLine();
                            Console.Write("Año de fabricación: ");
                            String año = Console.ReadLine();
                            Console.Write("Costo de adquisición: ");
                            double costo = Convert.ToDouble(Console.ReadLine());

                            Vehículo vehiculo = new Vehículo(modelo, año, costo);
                            registro.AgregarVehiculo(vehiculo);

                            Console.Write("¿Deseas agregar un gasto de mantenimiento? (S/N): ");
                            string respuesta = Console.ReadLine();

                            if (respuesta.ToUpper() == "S")
                            {
                                Console.Write("Monto del gasto de mantenimiento: ");
                                double gastoMantenimiento = Convert.ToDouble(Console.ReadLine());
                                vehiculo.GastosMantenimiento.Add(gastoMantenimiento);
                            }
                            else
                            {
                                Console.WriteLine("Los datos quedan sin cambios");
                            }
                            break;
                        case 2:
                            Console.WriteLine("Lista de Vehiculos ingresados:");
                            List<Vehículo> vehiculos = registro.ObtenerListaVehiculos();
                            foreach (var v in vehiculos)
                            {
                                Console.WriteLine($"Modelo: {v.Modelo}, Año: {v.Año_fabricacion}, Costo de adquisicion: {v.CostoAdquisicion:C}");
                            }
                            break;
                        case 3:
                            Console.WriteLine("Buscar un vehiculo por modelo:");
                            string modeloBuscar = Console.ReadLine();
                            Vehículo vehiculoEncontrado = registro.BuscarVehiculoPorModelo(modeloBuscar);
                            if (vehiculoEncontrado != null)
                            {
                                Console.WriteLine($"Modelo: {vehiculoEncontrado.Modelo}, Año: {vehiculoEncontrado.Año_fabricacion}, Costo de adquisicion: {vehiculoEncontrado.CostoAdquisicion:C}");
                            }
                            else
                            {
                                Console.WriteLine("Vehículo no encontrado.");
                            }
                            break;
                        case 4:
                            Console.WriteLine("Calcular el costo total:");
                            String Modelocalcular = Console.ReadLine();
                            double costoMantenimiento = registro.CalcularCostoTotalMantenimientoVehiculo(Modelocalcular);
                            Console.WriteLine($"El costo total de mantenimiento del vehículo es: {costoMantenimiento:C}");
                            break;
                        default:
                        Console.WriteLine("Numero invalido, elige entre 1 a 5.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Entrada no valida. Por favor, ingresa un numero.");
                }
            } while (seleccion != 5);
        }
    }
}
