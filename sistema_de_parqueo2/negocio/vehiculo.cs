using System;

namespace sistema_de_parqueo2.Negocio
{
    public abstract class Vehiculo
    {
        public string Placa { get; set; }
        public string TipoVehiculo { get; set; }

        // Método virtual sobreescrito por cada subclase
        public virtual decimal calcularTarifa(int minutos)
        {
            return 0;
        }

        // Método normal 1: obtener descripción del vehículo
        public string obtenerDescripcion()
        {
            return $"Vehículo tipo {TipoVehiculo} con placa {Placa}";
        }

        // Método normal 2: verificar si la placa es válida
        public bool validarPlaca()
        {
            return !string.IsNullOrEmpty(Placa) && Placa.Length >= 5;
        }

        // Método normal 3: obtener tarifa por hora
        public abstract decimal obtenerTarifaHora();

        // Método normal 4: calcular descuento por tiempo
        public decimal calcularDescuento(int minutos)
        {
            if (minutos > 480) // más de 8 horas
                return calcularTarifa(minutos) * 0.10m; // 10% descuento
            return 0;
        }

        public string obtenerDescripcion11()
        {
            return $"Vehículo tipo {TipoVehiculo} con placa {Placa}";
        }

        public bool validarPlaca11()
        {
            return !string.IsNullOrWhiteSpace(Placa);
        }

        public string obtenerTipo()
        {
            return TipoVehiculo;
        }

        public bool esPlacaLarga()
        {
            return Placa.Length >= 6;
        }

    }

    public class AutoParticular : Vehiculo
    {
        public AutoParticular() { TipoVehiculo = "AutoParticular"; }
        public AutoParticular(string placa)
        {
            Placa = placa;
            TipoVehiculo = "AutoParticular";
        }

        public override decimal calcularTarifa(int minutos)
        {
            int bloques = (int)Math.Ceiling(minutos / 30.0);
            return bloques * 37.5m;
        }

        public override decimal obtenerTarifaHora() => 75m;
    }

    public class Motocicleta : Vehiculo
    {
        public Motocicleta() { TipoVehiculo = "Motocicleta"; }
        public Motocicleta(string placa)
        {
            Placa = placa;
            TipoVehiculo = "Motocicleta";
        }

        public override decimal calcularTarifa(int minutos)
        {
            int bloques = (int)Math.Ceiling(minutos / 30.0);
            return bloques * 20m;
        }

        public override decimal obtenerTarifaHora() => 40m;
    }

    public class AutoBus : Vehiculo
    {
        public AutoBus() { TipoVehiculo = "AutoBus"; }
        public AutoBus(string placa)
        {
            Placa = placa;
            TipoVehiculo = "AutoBus";
        }

        public override decimal calcularTarifa(int minutos)
        {
            int bloques = (int)Math.Ceiling(minutos / 30.0);
            return bloques * 125m;
        }

        public override decimal obtenerTarifaHora() => 250m;
    }

    public static class TarifaService
    {
        // Func<> para cálculo de cobro
        public static Func<string, int, decimal> Calcular = (tipo, minutos) =>
        {
            Vehiculo v;
            if (tipo == "AutoParticular") v = new AutoParticular();
            else if (tipo == "Motocicleta") v = new Motocicleta();
            else v = new AutoBus();
            return v.calcularTarifa(minutos);
        };

        // Demostración de polimorfismo
        public static string ObtenerInfo(Vehiculo v)
        {
            return $"{v.obtenerDescripcion()} — Tarifa: RD$ {v.obtenerTarifaHora()}/h";
        }
    }

    public class Ticket
    {
        public string Placa { get; set; }
        public DateTime Entrada { get; set; }
        public string TipoVehiculo { get; set; }

        // Constructor parametrizado — entrada normal
        public Ticket(string placa, DateTime entrada)
        {
            Placa = placa;
            Entrada = entrada;
        }

        // Constructor vacío — abono mensual
        public Ticket() { }

        public int CalcularMinutos()
        {
            return (int)(DateTime.Now - Entrada).TotalMinutes;
        }
    }

    // Destructor: registra cierre de turno en log
    public class TurnoOperador
    {
        public string Operador { get; set; }
        public DateTime Inicio { get; set; }

        public TurnoOperador(string operador)
        {
            Operador = operador;
            Inicio = DateTime.Now;
        }

        public TurnoOperador()
        {
            Operador = "Sin asignar";
            Inicio = DateTime.Now;
        }

        // ~TurnoOperador: libera el turno y registra en log al cerrar
        ~TurnoOperador()
        {
            try
            {
                System.IO.File.AppendAllText("log_turnos.txt",
                    $"[CIERRE] Operador: {Operador} — Inicio: {Inicio} — Fin: {DateTime.Now}\n");
            }
            catch { }
        }
    }
}
