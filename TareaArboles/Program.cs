using System;

namespace SolucionArboles
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TAREA DE ÁRBOLES BINARIOS (BST) ===");
            Console.WriteLine("=======================================");

            ResolverP1_Paqueteria();
            ResolverP2_Universidad();
            ResolverP3_Biblioteca();
            ResolverP4_Hospital();
            ResolverP5_Bodega();
            ResolverP6_Desempeno();
            ResolverP7_Migracion();
            ResolverP8_IoT();

            Console.WriteLine("\n\n[FIN DEL PROGRAMA - Presiona Enter]");
            Console.ReadLine();
        }

        static void ResolverP1_Paqueteria()
        {
            Console.WriteLine("\n--- PROBLEMA 1: PAQUETERÍA ---");
            BST<Paquete> arbol = new BST<Paquete>();
            int[] claves = { 50, 20, 80, 10, 30, 25, 70, 90 };

            foreach (var k in claves)
                arbol.Insertar(k, new Paquete { Cliente = "C-" + k, Direccion = "Dir-" + k });

            Console.Write("Recorrido InOrden (Reporte): ");
            arbol.InOrden(arbol.Root);

            // Actualizar 30
            arbol.Insertar(30, new Paquete { Cliente = "C-30", Direccion = "NUEVA DIRECCION" });
            Console.WriteLine($"\nOrden 30 actualizada: {arbol.Buscar(30).Value.Direccion}");

            // Eliminar 20
            Console.WriteLine("Eliminando orden 20 (Nodo con 2 hijos)...");
            arbol.Eliminar(20);
            Console.Write("Árbol tras eliminación: ");
            arbol.InOrden(arbol.Root);
        }

        static void ResolverP2_Universidad()
        {
            Console.WriteLine("\n\n--- PROBLEMA 2: UNIVERSIDAD ---");
            BST<string> arbol = new BST<string>();
            int[] carnets = { 1050, 1020, 1100, 1010, 1030, 1080, 1150 };
            foreach (var c in carnets) arbol.Insertar(c, "Alumno " + c);

            Console.WriteLine($"¿Existe 1020?: {arbol.Buscar(1020) != null}");
            Console.WriteLine($"¿Existe 1050?: {arbol.Buscar(1050) != null}");
            Console.WriteLine($"¿Existe 1100?: {arbol.Buscar(1100) != null}");

            Console.WriteLine("Eliminando 1050 (Raíz)...");
            arbol.Eliminar(1050);

            Console.WriteLine($"Altura del árbol tras eliminar: {arbol.ObtenerAltura(arbol.Root)}");
            Console.WriteLine("Desventaja BST no balanceado: Búsquedas lentas si los datos entran ordenados.");
        }

        static void ResolverP3_Biblioteca()
        {
            Console.WriteLine("\n--- PROBLEMA 3: BIBLIOTECA ---");
            BST<Libro> arbol = new BST<Libro>();
            int[] codigos = { 40, 20, 60, 10, 30, 50, 70, 65, 80 };
            foreach (var c in codigos) arbol.Insertar(c, new Libro { Titulo = "Titulo " + c });

            // Traza búsqueda
            arbol.BuscarConTraza(33);

            Console.WriteLine($"Cód Mínimo: {arbol.ObtenerMinimo(arbol.Root).Key}");
            Console.WriteLine($"Cód Máximo: {arbol.ObtenerMaximo(arbol.Root).Key}");

            Console.Write("PostOrden: ");
            arbol.PostOrden(arbol.Root);
            Console.WriteLine("\n(El PostOrden es útil para liberar memoria).");

            arbol.Eliminar(60);
            Console.WriteLine("Libro 60 eliminado.");
        }

        static void ResolverP4_Hospital()
        {
            Console.WriteLine("\n--- PROBLEMA 4: HOSPITAL ---");
            BST<Cita> arbol = new BST<Cita>();
            int[] citas = { 15, 10, 25, 5, 12, 20, 30, 11, 13 };
            foreach (var c in citas) arbol.Insertar(c, new Cita { Paciente = "Pac-" + c });

            // Duplicado
            arbol.Insertar(10, new Cita { Paciente = "Pac-10 CORREGIDO" });
            Console.WriteLine($"Cita 10 actualizada: {arbol.Buscar(10).Value.Paciente}");

            // Eliminar
            arbol.Eliminar(25);
            Console.Write("PreOrden tras eliminar 25: ");
            arbol.PreOrden(arbol.Root);
        }

        static void ResolverP5_Bodega()
        {
            Console.WriteLine("\n\n--- PROBLEMA 5: BODEGA ---");
            BST<Producto> arbol = new BST<Producto>();
            int[] codigos = { 500, 250, 750, 125, 375, 625, 900, 100, 130, 620, 630 };
            foreach (var c in codigos) arbol.Insertar(c, new Producto { Nombre = "Prod " + c, Existencia = 10 });

            Console.Write("Inventario ordenado (InOrden): ");
            arbol.InOrden(arbol.Root);

            // Actualizar y Eliminar
            var p = arbol.Buscar(620);
            if (p != null) p.Value.Existencia = 0;

            arbol.Eliminar(375);
            Console.WriteLine("\nProd 620 a cero y 375 eliminado.");
        }

        static void ResolverP6_Desempeno()
        {
            Console.WriteLine("\n--- PROBLEMA 6: DESEMPEÑO ---");
            BST<int> a1 = new BST<int>();
            BST<int> a2 = new BST<int>();

            int[] ordenado = { 1, 2, 3, 4, 5, 6, 7 };
            int[] desordenado = { 4, 2, 6, 1, 3, 5, 7 };

            foreach (var i in ordenado) a1.Insertar(i, i);
            foreach (var i in desordenado) a2.Insertar(i, i);

            Console.WriteLine($"Altura insertando ordenado (1,2,3...): {a1.ObtenerAltura(a1.Root)} (Malo)");
            Console.WriteLine($"Altura insertando aleatorio (4,2,6...): {a2.ObtenerAltura(a2.Root)} (Bueno)");
        }

        static void ResolverP7_Migracion()
        {
            Console.WriteLine("\n--- PROBLEMA 7: MIGRACIÓN ---");
            BST<string> arbol = new BST<string>();
            int[] ids = { 1000, 900, 1100, 850, 950, 1050, 1200, 930, 960 };
            foreach (var i in ids) arbol.Insertar(i, "Usuario");

            Console.Write("Exportación Ascendente (InOrden): ");
            arbol.InOrden(arbol.Root);

            arbol.Eliminar(900);
            Console.WriteLine("\nUsuario 900 eliminado.");
        }

        static void ResolverP8_IoT()
        {
            Console.WriteLine("\n--- PROBLEMA 8: IoT ---");
            BST<DispositivoIoT> arbol = new BST<DispositivoIoT>();
            int[] ids = { 40, 10, 20, 5, 50, 45, 60, 42 };
            foreach (var i in ids) arbol.Insertar(i, new DispositivoIoT { Nombre = "Sensor-" + i, Firmware = "1.0" });

            Console.WriteLine($"¿Existe Disp 42?: {arbol.Buscar(42) != null}");

            Console.Write("Camino al 42: ");
            arbol.BuscarConTraza(42);

            arbol.Insertar(10, new DispositivoIoT { Nombre = "Sensor-10", Firmware = "2.0" });
            Console.WriteLine($"Disp 10 actualizado a Firmware: {arbol.Buscar(10).Value.Firmware}");

            arbol.Eliminar(40);
            Console.WriteLine("Disp 40 eliminado.");
        }
    }
}