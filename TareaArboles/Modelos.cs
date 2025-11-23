using System;

namespace SolucionArboles
{
    // Problema 1: Paquetería
    public class Paquete
    {
        public string Cliente;
        public string Direccion;
        public double Peso;

        public override string ToString() { return $"Cliente: {Cliente}, Dir: {Direccion}"; }
    }

    // Problema 3: Libros
    public class Libro
    {
        public string Titulo;
        public override string ToString() { return Titulo; }
    }

    // Problema 4: Citas Médicas
    public class Cita
    {
        public string Paciente;
        public string Especialidad;
        public string Hora;
        public override string ToString() { return $"{Paciente} ({Hora})"; }
    }

    // Problema 5: Inventario
    public class Producto
    {
        public string Nombre;
        public string Categoria;
        public int Existencia;
        public override string ToString() { return $"{Nombre} (Stock: {Existencia})"; }
    }

    // Problema 8: IoT
    public class DispositivoIoT
    {
        public string Nombre;
        public string Firmware;
        public override string ToString() { return $"{Nombre} [v.{Firmware}]"; }
    }
}