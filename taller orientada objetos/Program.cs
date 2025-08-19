using System;
using System.Collections.Generic;

// =============================
// EJERCICIO 1: Persona
// =============================
class Persona
{
    private string nombre;
    private int edad;
    private string documento;

    public string Nombre
    {
        get => nombre;
        set => nombre = value;
    }

    public int Edad
    {
        get => edad;
        set
        {
            if (value < 0)
                throw new ArgumentException("La edad no puede ser negativa.");
            edad = value;
        }
    }

    public string Documento
    {
        get => documento;
        set => documento = value;
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Nombre: {Nombre}, Edad: {Edad}, Documento: {Documento}");
    }

    public bool EsMayorDeEdad() => Edad >= 18;
}

// =============================
// EJERCICIO 2: Cuenta Bancaria
// =============================
class CuentaBancaria
{
    private string titular;
    private decimal saldo;
    private string numeroCuenta;

    public string Titular { get => titular; set => titular = value; }
    public decimal Saldo { get => saldo; private set => saldo = value; }
    public string NumeroCuenta { get => numeroCuenta; set => numeroCuenta = value; }

    public void Depositar(decimal cantidad)
    {
        if (cantidad > 0) Saldo += cantidad;
    }

    public void Retirar(decimal cantidad)
    {
        if (cantidad > 0 && Saldo - cantidad >= 0) Saldo -= cantidad;
        else Console.WriteLine("Fondos insuficientes.");
    }

    public void MostrarSaldo()
    {
        Console.WriteLine($"Saldo actual: {Saldo:C}");
    }
}

// =============================
// EJERCICIO 3: Vehículos
// =============================
abstract class Vehiculo
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Año { get; set; }
    public decimal Precio { get; set; }

    public abstract void MostrarInfo();
}

class Automovil : Vehiculo
{
    public int CantidadPuertas { get; set; }

    public override void MostrarInfo()
    {
        Console.WriteLine($"Automóvil: {Marca} {Modelo} ({Año}), Puertas: {CantidadPuertas}, Precio: {Precio:C}");
    }
}

class Motocicleta : Vehiculo
{
    public int Cilindraje { get; set; }

    public override void MostrarInfo()
    {
        Console.WriteLine($"Motocicleta: {Marca} {Modelo} ({Año}), Cilindraje: {Cilindraje}cc, Precio: {Precio:C}");
    }
}

// =============================
// EJERCICIO 4: Tienda Online
// =============================
abstract class Producto
{
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }

    public abstract void AplicarDescuento();
    public virtual void MostrarInfo()
    {
        Console.WriteLine($"Producto: {Nombre}, Precio: {Precio:C}, Stock: {Stock}");
    }
}

class Electronico : Producto
{
    public int GarantiaMeses { get; set; }

    public override void AplicarDescuento()
    {
        Precio -= Precio * 0.10m;
    }

    public override void MostrarInfo()
    {
        Console.WriteLine($"Electrónico: {Nombre}, Precio con descuento: {Precio:C}, Garantía: {GarantiaMeses} meses");
    }
}

class Ropa : Producto
{
    public string Talla { get; set; }

    public override void AplicarDescuento()
    {
        Precio -= Precio * 0.20m;
    }

    public override void MostrarInfo()
    {
        Console.WriteLine($"Ropa: {Nombre}, Precio con descuento: {Precio:C}, Talla: {Talla}");
    }
}

// =============================
// EJERCICIO 5: Empleados
// =============================
abstract class Empleado
{
    public string Nombre { get; set; }
    public decimal SalarioBase { get; set; }
    public abstract decimal CalcularSalario();
}

class EmpleadoTiempoCompleto : Empleado
{
    public override decimal CalcularSalario() => SalarioBase;
}

class EmpleadoPorHoras : Empleado
{
    public int HorasTrabajadas { get; set; }
    public override decimal CalcularSalario() => HorasTrabajadas * SalarioBase;
}

// =============================
// EJERCICIO 6: Facturación
// =============================
abstract class Factura
{
    public int NumeroFactura { get; set; }
    public string Cliente { get; set; }
    public decimal Total { get; set; }

    public abstract void GenerarFactura();
}

class FacturaElectronica : Factura
{
    public override void GenerarFactura()
    {
        Console.WriteLine($"Factura electrónica #{NumeroFactura} enviada por email a {Cliente}. Total: {Total:C}");
    }
}

class FacturaFisica : Factura
{
    public override void GenerarFactura()
    {
        Console.WriteLine($"Factura física #{NumeroFactura} impresa para {Cliente}. Total: {Total:C}");
    }
}

// =============================
// EJERCICIO 7: Publicaciones
// =============================
abstract class Publicacion
{
    public string Autor { get; set; }
    public string Contenido { get; set; }
    public DateTime FechaPublicacion { get; set; }

    public abstract void MostrarPublicacion();
}

class PublicacionTexto : Publicacion
{
    public override void MostrarPublicacion()
    {
        Console.WriteLine($"[Texto] {Autor}: {Contenido} ({FechaPublicacion})");
    }
}

class PublicacionImagen : Publicacion
{
    public string UrlImagen { get; set; }
    public override void MostrarPublicacion()
    {
        Console.WriteLine($"[Imagen] {Autor}: {Contenido}, Imagen: {UrlImagen} ({FechaPublicacion})");
    }
}

class PublicacionVideo : Publicacion
{
    public string UrlVideo { get; set; }
    public int Duracion { get; set; }

    public override void MostrarPublicacion()
    {
        Console.WriteLine($"[Video] {Autor}: {Contenido}, Video: {UrlVideo}, Duración: {Duracion} seg. ({FechaPublicacion})");
    }
}

// =============================
// EJERCICIO 8: Reservas Hotel
// =============================
interface IReservable
{
    void Reservar();
    void CancelarReserva();
}

class HabitacionHotel : IReservable
{
    public int NumeroHabitacion { get; set; }

    public void Reservar() => Console.WriteLine($"Habitación {NumeroHabitacion} reservada.");
    public void CancelarReserva() => Console.WriteLine($"Reserva de habitación {NumeroHabitacion} cancelada.");
}

class SalonEventos : IReservable
{
    public string NombreSalon { get; set; }

    public void Reservar() => Console.WriteLine($"Salón {NombreSalon} reservado.");
    public void CancelarReserva() => Console.WriteLine($"Reserva del salón {NombreSalon} cancelada.");
}

// =============================
// MAIN
// =============================
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== EJERCICIO 1: Persona ===");
        Persona persona = new Persona { Nombre = "Carlos", Edad = 25, Documento = "123456" };
        persona.MostrarDatos();
        Console.WriteLine($"¿Es mayor de edad?: {persona.EsMayorDeEdad()}");

        Console.WriteLine("\n=== EJERCICIO 2: Cuenta Bancaria ===");
        CuentaBancaria cuenta = new CuentaBancaria { Titular = "Ana", NumeroCuenta = "001" };
        cuenta.Depositar(500);
        cuenta.Retirar(200);
        cuenta.MostrarSaldo();

        Console.WriteLine("\n=== EJERCICIO 3: Vehículos ===");
        List<Vehiculo> vehiculos = new List<Vehiculo>
        {
            new Automovil { Marca="Toyota", Modelo="Corolla", Año=2020, Precio=20000, CantidadPuertas=4 },
            new Motocicleta { Marca="Yamaha", Modelo="R3", Año=2021, Precio=7000, Cilindraje=300 }
        };
        vehiculos.ForEach(v => v.MostrarInfo());

        Console.WriteLine("\n=== EJERCICIO 4: Tienda Online ===");
        List<Producto> productos = new List<Producto>
        {
            new Electronico { Nombre="Laptop", Precio=1000, Stock=5, GarantiaMeses=24 },
            new Ropa { Nombre="Camiseta", Precio=50, Stock=20, Talla="M" }
        };
        productos.ForEach(p => { p.AplicarDescuento(); p.MostrarInfo(); });

        Console.WriteLine("\n=== EJERCICIO 5: Empleados ===");
        Empleado e1 = new EmpleadoTiempoCompleto { Nombre = "Luis", SalarioBase = 1500 };
        Empleado e2 = new EmpleadoPorHoras { Nombre = "Pedro", SalarioBase = 20, HorasTrabajadas = 100 };
        Console.WriteLine($"{e1.Nombre}, Salario: {e1.CalcularSalario():C}");
        Console.WriteLine($"{e2.Nombre}, Salario: {e2.CalcularSalario():C}");

        Console.WriteLine("\n=== EJERCICIO 6: Facturación ===");
        List<Factura> facturas = new List<Factura>
        {
            new FacturaElectronica { NumeroFactura=1, Cliente="Carlos", Total=250 },
            new FacturaFisica { NumeroFactura=2, Cliente="Ana", Total=300 }
        };
        facturas.ForEach(f => f.GenerarFactura());

        Console.WriteLine("\n=== EJERCICIO 7: Publicaciones ===");
        List<Publicacion> publicaciones = new List<Publicacion>
        {
            new PublicacionTexto { Autor="Maria", Contenido="Hola a todos!", FechaPublicacion=DateTime.Now },
            new PublicacionImagen { Autor="Juan", Contenido="Foto de mis vacaciones", UrlImagen="img.jpg", FechaPublicacion=DateTime.Now },
            new PublicacionVideo { Autor="Sofia", Contenido="Nuevo vlog", UrlVideo="video.mp4", Duracion=120, FechaPublicacion=DateTime.Now }
        };
        publicaciones.ForEach(p => p.MostrarPublicacion());

        Console.WriteLine("\n=== EJERCICIO 8: Reservas de Hotel ===");
        List<IReservable> reservables = new List<IReservable>
        {
            new HabitacionHotel { NumeroHabitacion=101 },
            new SalonEventos { NombreSalon="Gran Salón" }
        };
        reservables.ForEach(r => { r.Reservar(); r.CancelarReserva(); });
    }
}
