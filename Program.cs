using HayDay_DeLeonGomez_1192926;
using System;
using System.Globalization;
using System.Text;

namespace HayDay_TheGame
{
    internal class Program
    {
        static double caja;
        static double capitalInicial;
        static double sueldoMensual;
        static double ingresosTotales;
        static double materiaPrima;
        static double manoObra;

        static int empleados;
        static int mesesRestantesSimulacion;
        static int filas;
        static int columnas;
        static int opcionMenu;

        static int semillasTrigo;
        static int semillasRepollo;
        static int semillasTomate;
        static int semillasCalabaza;
        static int semillasEsparrago;

        static Parcela[,] parcelas;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            Console.Title = "HayDay, The Game";

            MostrarPantallaInicio();
            ConfigurarSimulacion();
            CrearGranja();
            EjecutarMenuPrincipal();
            MostrarCausaFinalizacion();
            MostrarReporteFinal();

            EscribirColor("\nPresione cualquier tecla para cerrar HayDay, The Game...", ConsoleColor.DarkGray);
            Console.ReadKey();
        }

        static void MostrarPantallaInicio()
        {
            Console.Clear();

            EscribirColor("==============================================", ConsoleColor.Cyan);
            EscribirColor("              HAYDAY, v 2.3.40                ", ConsoleColor.Yellow);
            EscribirColor("==============================================", ConsoleColor.Cyan);

            Console.WriteLine();
            EscribirColor("La consola desperto. La granja esta esperando ordenes.", ConsoleColor.Gray);
            EscribirColor("Compra semillas, siembra lo más que puedas, y más importante. Logra sobrevivir...", ConsoleColor.Gray);
            Console.WriteLine();

            EscribirColor("Presione cualquier tecla para iniciar...", ConsoleColor.DarkGray);
            Console.ReadKey();
        }

        static void ConfigurarSimulacion()
        {
            Console.Clear();

            EscribirColor("========== ANTES DE EMPEZAR, UNOS AJUSTES ==========", ConsoleColor.Cyan);
            Console.WriteLine();

            caja = LeerDoubleMayorQueCero("Ingrese el dinero inicial: Q");
            capitalInicial = caja;

            empleados = LeerEnteroMayorQueCero("Ingrese el numero de empleados: ");
            sueldoMensual = LeerDoubleMayorQueCero("Ingrese el sueldo mensual por empleado: Q");
            mesesRestantesSimulacion = LeerEnteroMayorQueCero("Ingrese los meses a simular: ");
            filas = LeerEnteroMayorQueCero("Ingrese la cantidad de filas de la granja: ");
            columnas = LeerEnteroMayorQueCero("Ingrese la cantidad de columnas de la granja: ");

            ingresosTotales = 0;
            materiaPrima = 0;
            manoObra = 0;

            semillasTrigo = 0;
            semillasRepollo = 0;
            semillasTomate = 0;
            semillasCalabaza = 0;
            semillasEsparrago = 0;

            opcionMenu = 0;

            EscribirColor("\nLa granja fue configurada correctamente.", ConsoleColor.Green);
            EscribirColor("Presione cualquier tecla para entrar al menu principal...", ConsoleColor.DarkGray);
            Console.ReadKey();
        }

        static void CrearGranja()
        {
            parcelas = new Parcela[filas, columnas];

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    parcelas[i, j] = new Parcela();
                }
            }
        }

        static void EjecutarMenuPrincipal()
        {
            while (mesesRestantesSimulacion > 0 && caja > 0 && opcionMenu != 5)
            {
                Console.Clear();
                MostrarEncabezadoJuego();
                MostrarEstadoRapido();

                EscribirColor("========== MENU PRINCIPAL ==========", ConsoleColor.Cyan);
                Console.WriteLine("1. Mercado de semillas");
                Console.WriteLine("2. Sembrar una parcela");
                Console.WriteLine("3. Ver mapa y consultar parcela");
                Console.WriteLine("4. Avanzar al siguiente mes");
                Console.WriteLine("5. Cerrar la granja");
                Console.WriteLine();

                opcionMenu = LeerOpcionMenuPrincipal();

                switch (opcionMenu)
                {
                    case 0:
                        break;

                    case 1:
                        ComprarSemillas();
                        break;

                    case 2:
                        SembrarParcela();
                        break;

                    case 3:
                        ConsultarParcelas();
                        break;

                    case 4:
                        AvanzarMes();
                        break;

                    case 5:
                        EscribirColor("\nSe acabó el turno...No olvides guardar la partida!", ConsoleColor.DarkGray);
                        Pausar();
                        break;
                }
            }
        }

        static void MostrarEncabezadoJuego()
        {
            EscribirColor("==============================================", ConsoleColor.Cyan);
            EscribirColor("              HAYDAY, THE GAME                ", ConsoleColor.Yellow);
            EscribirColor("==============================================", ConsoleColor.Cyan);
            Console.WriteLine();
        }

        static void MostrarEstadoRapido()
        {
            EscribirColor("Estado de la granja", ConsoleColor.Cyan);

            EscribirColorSinSalto("Caja actual: ", ConsoleColor.Gray);
            EscribirColor("Q" + caja.ToString("0.00"), ConsoleColor.Yellow);

            EscribirColorSinSalto("Meses restantes: ", ConsoleColor.Gray);
            EscribirColor(mesesRestantesSimulacion.ToString(), ConsoleColor.White);

            EscribirColorSinSalto("Empleados: ", ConsoleColor.Gray);
            EscribirColor(empleados.ToString(), ConsoleColor.White);

            Console.WriteLine();
        }

        static void ActivarEasterEgg()
        {
            Console.Clear();

            EscribirColor("==============================================", ConsoleColor.DarkCyan);
            EscribirColor("  QUIEN DIJO QUE NO HABÍAN EASTER EGGS EN C#?        ", ConsoleColor.Yellow);
            EscribirColor("==============================================", ConsoleColor.DarkCyan);

            Console.WriteLine();
            EscribirColor("Codigo reconocido: 1192926", ConsoleColor.Cyan);
            EscribirColor("Modo secreto: EL DUEÑO DE LA GRANJA", ConsoleColor.Green);
            Console.WriteLine();

            EscribirColor("La consola reconoce al creador de esta granja.", ConsoleColor.Gray);
            EscribirColor("No se altero la caja, no se regalaron semillas y no se rompio la simulacion.", ConsoleColor.DarkGray);
            EscribirColor("Solo se activo una marca secreta del programador.", ConsoleColor.DarkGray);
            EscribirColor("""
                SANTOS BACALAOS ES EL JEFE
                """, ConsoleColor.DarkGray);
            EscribirColor("""
                ⡿⠟⠃⠀⡀⢀⠀⡀⠀⠀⠀⠀⠀⠀⠀⢀⠀⡀⢀⠀⡀⢀⠀⡀⢀⠀⡀⢀⠀⡀⢀⠀⡀⢀⠀⡀⠀⠀⡐⢌⡳⣿⣿⣿⡿⣟⡿⢯⡛⡽
                ⠀⠀⠄⠂⠀⠄⠠⠐⠀⠀⠀⠀⠀⠀⠀⢀⠂⠀⠄⠂⠀⠄⠂⠀⠄⠂⠀⠄⠂⠀⠄⠂⠀⠄⠐⠀⡁⠀⠐⡌⢶⣻⡾⣟⡿⣿⢽⣣⠟⣘
                ⠀⢁⠠⠈⠐⠀⠂⠀⠄⠀⠀⠀⠀⠀⠀⠀⠠⠁⠠⠈⢀⠂⠈⠄⠂⠈⠄⠂⠈⠄⠂⠈⠄⠈⡀⠂⢀⠁⠐⢌⡳⢯⣿⡿⣿⣽⡞⡵⢢⢅
                ⠀⠂⠀⠂⢁⠈⠀⢈⠀⠂⢀⠐⠀⡀⠄⠀⠁⠠⠁⠐⡀⠠⠁⠠⠈⡀⠂⠈⠄⠐⠈⡀⠂⢁⠠⠐⢀⠠⠀⢊⡝⣻⢷⣿⣟⡷⣹⡍⣇⢊
                ⠀⠈⠄⠁⠠⠀⠀⠀⠀⠁⢢⢈⡐⠠⠀⠄⠀⢁⠠⠁⢀⠐⠀⡁⠐⠀⠄⡁⠐⠈⡀⠄⠂⡀⠄⠐⢀⠠⠀⠰⡘⡭⣟⢾⡹⢞⡱⣚⠤⣋
                ⠀⢁⠠⠈⢀⠀⠀⠀⠀⣷⣦⣔⡀⠃⠌⠠⠀⠀⠄⠂⢀⠂⠁⡀⠌⠀⢂⠀⠌⠀⠄⠐⠀⠄⠐⠈⡀⢀⠂⠀⠰⠱⢌⠣⡙⢎⠱⢌⠲⢡
                ⠀⠂⢀⠂⠀⣄⢢⠀⠀⣿⣿⣿⣿⣶⣬⣀⠀⠈⠀⠌⢀⠀⢂⠠⠀⡁⠠⠀⠂⢁⠐⠈⠠⠈⢀⠂⠀⠄⠐⡀⠀⠀⠀⠀⠀⠀⠂⠈⠀⠀
                ⠀⠌⢀⠀⡸⢄⢣⢃⠀⠹⣿⣿⣿⣿⣿⣿⣿⣦⣀⠂⠀⠌⠀⠠⠐⠀⠄⠁⡐⠀⠄⡈⠄⠂⠠⠀⠡⠐⢀⠠⠀⠀⠀⠀⠀⢀⣠⣴⣾⣿
                ⠀⠄⠂⢠⡑⢎⠢⣉⠂⠈⢻⣿⣿⣿⣿⣿⣿⣿⣿⣷⣤⡀⠈⠄⠠⠁⡐⠀⠄⠂⠠⠀⠄⠂⢁⠠⠁⡀⠂⡀⠀⣀⣤⣶⣿⣿⣿⣿⣿⣿
                ⠀⡐⠀⠦⡘⠦⡑⠄⡈⠄⠀⠻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣆⣀⣐⣀⣀⣈⣤⣤⣡⣤⣤⣬⣤⣄⣀⣀⣤⣶⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿
                ⠀⠀⠈⠆⡉⠆⡑⢈⠀⠀⠀⠀⠙⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿
                ⠀⠀⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠹⢿⣿⠟⠛⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠃
                ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⡁⣲⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣧⡘⠿⠟⠃⠠⡘
                ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢰⣿⣿⣿⣿⣿⠻⠟⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠻⢿⣿⣿⣿⣿⣿⣿⡦⠀⢈⠡⠘
                ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠄⢠⣿⣿⣿⣿⡏⠰⠶⠀⠈⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠋⠰⡴⠀⠘⣿⣿⣿⣿⣿⣿⣆⠀⠂⠁
                ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⠂⣼⣿⣿⣿⣿⣦⣀⠀⠀⣰⣿⣿⣿⣿⣿⢿⣿⣿⣿⣿⣿⣶⡀⠀⢀⣰⣿⣿⣿⣿⣿⣿⣷⡄⠀⠁
                ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⡀⢰⣿⣿⣿⣿⣿⣿⣿⣷⣿⣿⣿⣿⣏⠁⠀⠛⢻⣿⣿⣿⣿⣿⣿⣶⣿⣿⣿⣿⣿⣿⣿⣿⣿⣦⠀⠀
                ⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⡀⠀⡿⠉⡀⢠⠀⠙⣿⣿⣿⣿⣿⣿⣿⣿⣷⣯⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠟⠋⢀⢀⠈⠙⢿⣿⣿⡄⠀
                ⠀⠀⠀⠀⠀⠀⡀⢀⠠⠐⠠⠐⠀⣇⠀⡘⠠⠈⠀⣼⣿⣿⣿⣿⣿⣿⡿⠛⢋⡉⣉⠛⢿⣿⣿⣿⣿⣿⣿⡀⠐⠌⡠⠉⠄⢸⣿⣿⣷⠀
                ⠀⡐⢈⡐⢨⠐⢄⠢⢄⠱⡈⠥⡀⢿⣷⣦⣥⣴⣾⣿⣿⣿⣿⣿⣿⡏⡀⡱⢎⠲⡥⢓⡀⢿⣿⣿⣿⣿⣿⣷⣦⣈⣀⣡⣴⣿⣿⣿⣿⠂
                ⢀⠢⢡⠘⡤⣉⢆⡓⣌⠣⢍⡒⢅⠘⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣧⣐⠩⠓⠌⠃⣠⣸⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣇
                ⠀⠂⡅⢪⢐⡡⠒⡬⢐⡃⢎⡘⠔⡠⠘⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣶⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿
                ⠀⠡⢀⠃⠰⣀⠣⢐⠡⡘⠤⠘⡐⢀⠂⠘⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿
                ⠀⠂⢀⠈⠐⠀⡐⠈⠄⠐⠠⠁⠐⠀⠠⢠⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿
                """, ConsoleColor.Yellow);

            Console.WriteLine();
            EscribirColor("Estadisticas actuales del rancho:", ConsoleColor.Cyan);

            EscribirColorSinSalto("Caja actual: ", ConsoleColor.Gray);
            EscribirColor("Q" + caja.ToString("0.00"), ConsoleColor.Yellow);

            EscribirColorSinSalto("Meses restantes: ", ConsoleColor.Gray);
            EscribirColor(mesesRestantesSimulacion.ToString(), ConsoleColor.White);

            EscribirColorSinSalto("Semillas totales en inventario: ", ConsoleColor.Gray);
            EscribirColor(ContarSemillasTotales().ToString(), ConsoleColor.Green);

            EscribirColorSinSalto("Parcelas ocupadas: ", ConsoleColor.Gray);
            EscribirColor(ContarParcelasOcupadas().ToString(), ConsoleColor.Cyan);

            Console.WriteLine();
            EscribirColor("Mensaje oculto:", ConsoleColor.Yellow);
            EscribirColor("\"La granja no se programó sola. Bienvenido a mi mundo. Att: Erick, el creador y patrón.\"", ConsoleColor.White);


            Pausar();
        }

        static void ComprarSemillas()
        {
            Console.Clear();
            MostrarEncabezadoJuego();

            EscribirColor("========== MERCADO DE SEMILLAS (El maní no cuenta) ==========", ConsoleColor.Cyan);

            double costosMensuales = empleados * sueldoMensual;
            double utilidadProyectada = caja - costosMensuales;

            Console.WriteLine();
            EscribirColor("Primero tenemos que ver si podrías sobrevivir el mes...", ConsoleColor.Gray);

            EscribirColorSinSalto("Caja disponible: ", ConsoleColor.Gray);
            EscribirColor("Q" + caja.ToString("0.00"), ConsoleColor.Yellow);

            EscribirColorSinSalto("Costos mensuales proyectados: ", ConsoleColor.Gray);
            EscribirColor("Q" + costosMensuales.ToString("0.00"), ConsoleColor.Yellow);

            EscribirColorSinSalto("Utilidad proyectada: ", ConsoleColor.Gray);

            if (utilidadProyectada >= 0)
            {
                EscribirColor("Q" + utilidadProyectada.ToString("0.00"), ConsoleColor.Green);
            }
            else
            {
                EscribirColor("Q" + utilidadProyectada.ToString("0.00"), ConsoleColor.Red);
                EscribirColor("\nUy! Mala Suerte. Compra bloqueada. La granja no puede comprar si la utilidad proyectada es negativa.", ConsoleColor.Red);
                Pausar();
                return;
            }

            Console.WriteLine();
            MostrarTablaCultivos();

            int tipoCultivo = LeerEnteroEnRango("\nSelecciona el tipo de semilla que desea comprar: ", 1, 5);
            double precioSemilla = ObtenerPrecioSemilla(tipoCultivo);

            if (precioSemilla > caja)
            {
                EscribirColor("\nNo hay dinero suficiente para comprar ni una semilla de ese cultivo. Debiste pensarlo antes granjero. Te toca buscar semillas de Chía.", ConsoleColor.Red);
                Pausar();
                return;
            }

            int cantidadCompra = LeerEnteroMayorQueCero("Ingresa la cantidad de semillas: ");
            double costoCompra = cantidadCompra * precioSemilla;

            while (costoCompra > caja)
            {
                EscribirColor("\nMejor pide un prestamo que ya no tienes fondos", ConsoleColor.Red);
                EscribirColor("CUIDADO, no estamos en USA, usa bien tu dinero Granjero.", ConsoleColor.DarkGray);

                cantidadCompra = LeerEnteroMayorQueCero("Ingresa una cantidad menor: ");
                costoCompra = cantidadCompra * precioSemilla;
            }

            caja -= costoCompra;
            materiaPrima += costoCompra;
            AumentarInventario(tipoCultivo, cantidadCompra);

            Console.WriteLine();
            EscribirColor("Compra registrada correctamente.", ConsoleColor.Green);
            EscribirColorSinSalto("Semillas compradas: ", ConsoleColor.Gray);
            EscribirColor(cantidadCompra + " de " + ObtenerNombreCultivo(tipoCultivo), ObtenerColorCultivo(tipoCultivo));

            EscribirColorSinSalto("Total pagado: ", ConsoleColor.Gray);
            EscribirColor("Q" + costoCompra.ToString("0.00"), ConsoleColor.Yellow);

            EscribirColorSinSalto("Caja restante: ", ConsoleColor.Gray);
            EscribirColor("Q" + caja.ToString("0.00"), ConsoleColor.Yellow);

            Pausar();
        }

        static void SembrarParcela()
        {
            Console.Clear();
            MostrarEncabezadoJuego();

            EscribirColor("========== A SEMBRAR GRANJERO! ==========", ConsoleColor.Cyan);
            Console.WriteLine();

            MostrarInventarioSemillas();
            Console.WriteLine();
            MostrarMapaParcelas();

            Console.WriteLine();
            EscribirColor("Recuerda: las filas y columnas empiezan en 0.", ConsoleColor.DarkGray);

            int filaSeleccionada = LeerEnteroEnRango("Ingrese fila: ", 0, filas - 1);
            int columnaSeleccionada = LeerEnteroEnRango("Ingrese columna: ", 0, columnas - 1);

            if (!parcelas[filaSeleccionada, columnaSeleccionada].EstaLibre())
            {
                EscribirColor("\nEsa parcela ya esta ocupada. Talvez más tarde...", ConsoleColor.Red);
                Pausar();
                return;
            }

            Console.WriteLine();
            MostrarTablaCultivos();

            int tipoCultivo = LeerEnteroEnRango("\nSeleccione el cultivo para sembrar: ", 1, 5);

            if (!HaySemillasDisponibles(tipoCultivo))
            {
                EscribirColor("\nNo hay semillas disponibles para ese cultivo.", ConsoleColor.Red);
                EscribirColor("¿Cómo vas a sembrar semillas si no has comprado? Jajaja a veces piensas como vaca granjero.", ConsoleColor.DarkGray);
                Pausar();
                return;
            }

            parcelas[filaSeleccionada, columnaSeleccionada].Sembrar(tipoCultivo);
            DescontarSemilla(tipoCultivo);

            Console.WriteLine();
            EscribirColor("Siembra realizada correctamente.", ConsoleColor.Green);

            EscribirColorSinSalto("Parcela sembrada: ", ConsoleColor.Gray);
            EscribirColor("(" + filaSeleccionada + ", " + columnaSeleccionada + ")", ConsoleColor.White);

            EscribirColorSinSalto("Cultivo: ", ConsoleColor.Gray);
            EscribirColor(ObtenerNombreCultivo(tipoCultivo), ObtenerColorCultivo(tipoCultivo));

            EscribirColorSinSalto("Tiempo para cosecha: ", ConsoleColor.Gray);
            EscribirColor(parcelas[filaSeleccionada, columnaSeleccionada].MesesRestantes + " mes(es)", ConsoleColor.White);

            Pausar();
        }

        static void ConsultarParcelas()
        {
            Console.Clear();
            MostrarEncabezadoJuego();

            EscribirColor("========== MAPA DE LA GRANJA ==========", ConsoleColor.Cyan);
            Console.WriteLine();

            MostrarMapaParcelas();

            Console.WriteLine();
            EscribirColor("Recuerde: las filas y columnas empiezan en 0.", ConsoleColor.DarkGray);

            int filaSeleccionada = LeerEnteroEnRango("Ingrese fila a consultar: ", 0, filas - 1);
            int columnaSeleccionada = LeerEnteroEnRango("Ingrese columna a consultar: ", 0, columnas - 1);

            Parcela parcelaConsultada = parcelas[filaSeleccionada, columnaSeleccionada];

            Console.WriteLine();
            EscribirColor("========== DETALLE DE PARCELA ==========", ConsoleColor.Cyan);

            EscribirColorSinSalto("Ubicacion: ", ConsoleColor.Gray);
            EscribirColor("(" + filaSeleccionada + ", " + columnaSeleccionada + ")", ConsoleColor.White);

            if (parcelaConsultada.EstaLibre())
            {
                EscribirColor("Estado: libre", ConsoleColor.DarkGreen);
                EscribirColor("Ingreso esperado: Q0.00", ConsoleColor.Yellow);
            }
            else
            {
                EscribirColor("Estado: ocupada", ConsoleColor.White);

                EscribirColorSinSalto("Cultivo: ", ConsoleColor.Gray);
                EscribirColor(parcelaConsultada.NombreCultivo, parcelaConsultada.ObtenerColorMapa());

                EscribirColorSinSalto("Meses de crecimiento: ", ConsoleColor.Gray);
                EscribirColor(parcelaConsultada.MesesCrecimiento.ToString(), ConsoleColor.White);

                EscribirColorSinSalto("Meses restantes: ", ConsoleColor.Gray);
                EscribirColor(parcelaConsultada.MesesRestantes.ToString(), ConsoleColor.White);

                EscribirColorSinSalto("Ingreso esperado: ", ConsoleColor.Gray);
                EscribirColor("Q" + parcelaConsultada.IngresoEsperado.ToString("0.00"), ConsoleColor.Yellow);
            }

            Pausar();
        }

        static void AvanzarMes()
        {
            Console.Clear();
            MostrarEncabezadoJuego();

            EscribirColor("========== AVANCE MENSUAL ==========", ConsoleColor.Cyan);
            Console.WriteLine();

            EscribirColor("El sol empieza a salir...el gallo canta...5 minutos más porfavor...", ConsoleColor.Gray);
            Console.WriteLine();

            double costosMensuales = empleados * sueldoMensual;

            caja -= costosMensuales;
            manoObra += costosMensuales;

            EscribirColorSinSalto("Salarios pagados este mes: ", ConsoleColor.Gray);
            EscribirColor("Q" + costosMensuales.ToString("0.00"), ConsoleColor.Yellow);

            Console.WriteLine();

            bool huboCultivos = false;
            bool huboCosecha = false;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (!parcelas[i, j].EstaLibre())
                    {
                        huboCultivos = true;

                        string nombreCultivo = parcelas[i, j].NombreCultivo;

                        parcelas[i, j].AvanzarMes();

                        EscribirColorSinSalto("Parcela (" + i + ", " + j + ") - ", ConsoleColor.Gray);
                        EscribirColorSinSalto(nombreCultivo, parcelas[i, j].ObtenerColorMapa());
                        EscribirColor(": " + parcelas[i, j].MesesRestantes + " mes(es) restante(s).", ConsoleColor.White);

                        if (parcelas[i, j].ListaParaCosechar())
                        {
                            double ingresoCosecha = parcelas[i, j].Cosechar();

                            caja += ingresoCosecha;
                            ingresosTotales += ingresoCosecha;
                            huboCosecha = true;

                            EscribirColorSinSalto("Cosecha lista en parcela (" + i + ", " + j + "): ", ConsoleColor.Green);
                            EscribirColor("+" + "Q" + ingresoCosecha.ToString("0.00"), ConsoleColor.Yellow);
                        }
                    }
                }
            }

            if (!huboCultivos)
            {
                EscribirColor("No habia cultivos sembrados este mes.", ConsoleColor.DarkGray);
            }

            if (!huboCosecha && huboCultivos)
            {
                EscribirColor("\nTodavia no hubo cosechas. Lo bueno lleva tiempo granjero!.", ConsoleColor.DarkGray);
            }

            mesesRestantesSimulacion--;

            Console.WriteLine();
            EscribirColorSinSalto("Caja actual: ", ConsoleColor.Gray);
            EscribirColor("Q" + caja.ToString("0.00"), caja > 0 ? ConsoleColor.Yellow : ConsoleColor.Red);

            EscribirColorSinSalto("Meses restantes de simulacion: ", ConsoleColor.Gray);
            EscribirColor(mesesRestantesSimulacion.ToString(), ConsoleColor.White);

            if (caja <= 0)
            {
                EscribirColor("\nLa caja llego a cero o menos. Además le debías dinero a los narcos. La granja entro en zona roja.", ConsoleColor.Red);
            }

            Pausar();
        }

        static void MostrarReporteFinal()
        {
            Console.Clear();
            MostrarEncabezadoJuego();

            double inventarioProceso = CalcularInventarioEnProceso();
            double utilidadFinal = capitalInicial + ingresosTotales + inventarioProceso - manoObra - materiaPrima;

            EscribirColor("========== ASÍ TERMINA TU ESTADÍA EN HAYDAY  ==========", ConsoleColor.Cyan);
            Console.WriteLine();

            EscribirColorSinSalto("Capital inicial: ", ConsoleColor.Gray);
            EscribirColor("Q" + capitalInicial.ToString("0.00"), ConsoleColor.Yellow);

            EscribirColorSinSalto("Ingresos por cosechas: ", ConsoleColor.Gray);
            EscribirColor("Q" + ingresosTotales.ToString("0.00"), ConsoleColor.Green);

            EscribirColorSinSalto("Inventario en proceso: ", ConsoleColor.Gray);
            EscribirColor("Q" + inventarioProceso.ToString("0.00"), ConsoleColor.Cyan);

            EscribirColorSinSalto("Mano de obra: ", ConsoleColor.Gray);
            EscribirColor("Q" + manoObra.ToString("0.00"), ConsoleColor.Red);

            EscribirColorSinSalto("Materia prima: ", ConsoleColor.Gray);
            EscribirColor("Q" + materiaPrima.ToString("0.00"), ConsoleColor.Red);

            EscribirColorSinSalto("Caja final: ", ConsoleColor.Gray);
            EscribirColor("Q" + caja.ToString("0.00"), caja >= 0 ? ConsoleColor.Yellow : ConsoleColor.Red);

            //Utilidad Final de acuerdo con los parametros del PDF
            Console.WriteLine();
            EscribirColorSinSalto("Utilidad final: ", ConsoleColor.Gray);
            EscribirColor("Q" + utilidadFinal.ToString("0.00"), utilidadFinal >= 0 ? ConsoleColor.Green : ConsoleColor.Red);

            Console.WriteLine();
            EscribirColor("Fin de la simulacion. La granja agradece todos tus esfuerzos. Te debemos un helado!", ConsoleColor.DarkGray);
        }

        static void MostrarCausaFinalizacion()
        {
            Console.Clear();
            MostrarEncabezadoJuego();

            EscribirColor("========== CIERRE DE SIMULACION ==========", ConsoleColor.Cyan);
            Console.WriteLine();

            if (caja <= 0)
            {
                EscribirColor("Te quedaste sin dinero, o los narcos te lo robaron. En cualquier caso, se acabó el juego...", ConsoleColor.Red);
            }
            else if (mesesRestantesSimulacion == 0)
            {
                EscribirColor("Todo lo bueno llega a su final, gracias por cuidar de la granja!", ConsoleColor.Green);
            }
            else if (opcionMenu == 5)
            {
                EscribirColor("Lástima que tengas que irte, vuelve pronto granjero!", ConsoleColor.Yellow);
            }

            Pausar();
        }

        static void MostrarTablaCultivos()
        {
            EscribirColor("Cultivos disponibles", ConsoleColor.Cyan);
            Console.WriteLine();

            EscribirColor("1. Trigo     | Costo: Q100.00 | Cosecha: Q130.00  | Tiempo: 1 mes", ConsoleColor.Yellow);
            EscribirColor("2. Repollo   | Costo: Q180.00 | Cosecha: Q280.00  | Tiempo: 2 meses", ConsoleColor.Green);
            EscribirColor("3. Tomate    | Costo: Q250.00 | Cosecha: Q450.00  | Tiempo: 3 meses", ConsoleColor.Red);
            EscribirColor("4. Calabaza  | Costo: Q220.00 | Cosecha: Q360.00  | Tiempo: 4 meses", ConsoleColor.DarkYellow);
            EscribirColor("5. Esparrago | Costo: Q500.00 | Cosecha: Q1000.00 | Tiempo: 6 meses", ConsoleColor.Cyan);
        }

        static void MostrarInventarioSemillas()
        {
            EscribirColor("Inventario de semillas", ConsoleColor.Cyan);

            EscribirColorSinSalto("Trigo: ", ConsoleColor.Yellow);
            Console.WriteLine(semillasTrigo);

            EscribirColorSinSalto("Repollo: ", ConsoleColor.Green);
            Console.WriteLine(semillasRepollo);

            EscribirColorSinSalto("Tomate: ", ConsoleColor.Red);
            Console.WriteLine(semillasTomate);

            EscribirColorSinSalto("Calabaza: ", ConsoleColor.DarkYellow);
            Console.WriteLine(semillasCalabaza);

            EscribirColorSinSalto("Esparrago: ", ConsoleColor.Cyan);
            Console.WriteLine(semillasEsparrago);
        }

        static void MostrarMapaParcelas()
        {
            EscribirColor("Mapa compatible de parcelas", ConsoleColor.Cyan);
            EscribirColor("[LIBRE] = parcela vacia", ConsoleColor.DarkGreen);
            Console.WriteLine();

            Console.Write("       ");

            for (int columna = 0; columna < columnas; columna++)
            {
                Console.Write("C" + columna.ToString().PadRight(7));
            }

            Console.WriteLine();

            for (int i = 0; i < filas; i++)
            {
                Console.Write("F" + i.ToString().PadRight(5));

                for (int j = 0; j < columnas; j++)
                {
                    EscribirColorSinSalto(parcelas[i, j].ObtenerEtiquetaMapa() + " ", parcelas[i, j].ObtenerColorMapa());
                }

                Console.WriteLine();
            }
        }

        static double CalcularInventarioEnProceso()
        {
            double inventarioProceso = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (!parcelas[i, j].EstaLibre())
                    {
                        inventarioProceso += parcelas[i, j].IngresoEsperado;
                    }
                }
            }

            return inventarioProceso;
        }

        static double ObtenerPrecioSemilla(int tipoCultivo)
        {
            switch (tipoCultivo)
            {
                case 1:
                    return 100;
                case 2:
                    return 180;
                case 3:
                    return 250;
                case 4:
                    return 220;
                case 5:
                    return 500;
                default:
                    return 0;
            }
        }

        static string ObtenerNombreCultivo(int tipoCultivo)
        {
            switch (tipoCultivo)
            {
                case 1:
                    return "Trigo";
                case 2:
                    return "Repollo";
                case 3:
                    return "Tomate";
                case 4:
                    return "Calabaza";
                case 5:
                    return "Esparrago";
                default:
                    return "Desconocido";
            }
        }

        static ConsoleColor ObtenerColorCultivo(int tipoCultivo)
        {
            switch (tipoCultivo)
            {
                case 1:
                    return ConsoleColor.Yellow;
                case 2:
                    return ConsoleColor.Green;
                case 3:
                    return ConsoleColor.Red;
                case 4:
                    return ConsoleColor.DarkYellow;
                case 5:
                    return ConsoleColor.Cyan;
                default:
                    return ConsoleColor.Gray;
            }
        }

        static bool HaySemillasDisponibles(int tipoCultivo)
        {
            switch (tipoCultivo)
            {
                case 1:
                    return semillasTrigo > 0;
                case 2:
                    return semillasRepollo > 0;
                case 3:
                    return semillasTomate > 0;
                case 4:
                    return semillasCalabaza > 0;
                case 5:
                    return semillasEsparrago > 0;
                default:
                    return false;
            }
        }

        static void AumentarInventario(int tipoCultivo, int cantidad)
        {
            switch (tipoCultivo)
            {
                case 1:
                    semillasTrigo += cantidad;
                    break;
                case 2:
                    semillasRepollo += cantidad;
                    break;
                case 3:
                    semillasTomate += cantidad;
                    break;
                case 4:
                    semillasCalabaza += cantidad;
                    break;
                case 5:
                    semillasEsparrago += cantidad;
                    break;
            }
        }

        static void DescontarSemilla(int tipoCultivo)
        {
            switch (tipoCultivo)
            {
                case 1:
                    semillasTrigo--;
                    break;
                case 2:
                    semillasRepollo--;
                    break;
                case 3:
                    semillasTomate--;
                    break;
                case 4:
                    semillasCalabaza--;
                    break;
                case 5:
                    semillasEsparrago--;
                    break;
            }
        }

        static int LeerOpcionMenuPrincipal()
        {
            while (true)
            {
                Console.Write("Seleccione una opcion: ");
                string entrada = Console.ReadLine();

                if (entrada.ToUpper() == "JEFE" || entrada == "1192926")
                {
                    ActivarEasterEgg();
                    return 0;
                }

                int opcion;

                if (int.TryParse(entrada, out opcion) && opcion >= 1 && opcion <= 5)
                {
                    return opcion;
                }

                EscribirColor("Error: ingresa una opcion entre 1 y 5.", ConsoleColor.Red);
            }
        }

        static int LeerEnteroMayorQueCero(string mensaje)
        {
            int valor;

            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out valor) || valor <= 0)
            {
                EscribirColor("Error: ingresa un numero entero mayor que 0.", ConsoleColor.Red);
                Console.Write(mensaje);
            }

            return valor;
        }

        static int LeerEnteroEnRango(string mensaje, int minimo, int maximo)
        {
            int valor;

            Console.Write(mensaje);

            while (!int.TryParse(Console.ReadLine(), out valor) || valor < minimo || valor > maximo)
            {
                EscribirColor("Error: ingresa un numero entre " + minimo + " y " + maximo + ".", ConsoleColor.Red);
                Console.Write(mensaje);
            }

            return valor;
        }

        static double LeerDoubleMayorQueCero(string mensaje)
        {
            double valor;
            string entrada;

            Console.Write(mensaje);
            entrada = Console.ReadLine();

            while (!double.TryParse(entrada.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out valor) || valor <= 0)
            {
                EscribirColor("Error: ingresa un numero mayor que 0.", ConsoleColor.Red);
                Console.Write(mensaje);
                entrada = Console.ReadLine();
            }

            return valor;
        }

        static void EscribirColor(string texto, ConsoleColor color)
        {
            ConsoleColor colorAnterior = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(texto);
            Console.ForegroundColor = colorAnterior;
        }

        static void EscribirColorSinSalto(string texto, ConsoleColor color)
        {
            ConsoleColor colorAnterior = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(texto);
            Console.ForegroundColor = colorAnterior;
        }

        static void Pausar()
        {
            Console.WriteLine();
            EscribirColor("Presiona cualquier tecla para continuar...", ConsoleColor.DarkGray);
            Console.ReadKey();
        }

        static int ContarSemillasTotales()
        {
            return semillasTrigo + semillasRepollo + semillasTomate + semillasCalabaza + semillasEsparrago;
        }

        static int ContarParcelasOcupadas()
        {
            int ocupadas = 0;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (!parcelas[i, j].EstaLibre())
                    {
                        ocupadas++;
                    }
                }
            }

            return ocupadas;
        }
    }
}