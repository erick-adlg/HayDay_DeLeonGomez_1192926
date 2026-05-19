using System;
using System.Collections.Generic;
using System.Text;

namespace HayDay_DeLeonGomez_1192926

{
    public class Parcela
    {
        public int CodigoCultivo { get; private set; }
        public string NombreCultivo { get; private set; }
        public int MesesCrecimiento { get; private set; }
        public int MesesRestantes { get; private set; }
        public double IngresoEsperado { get; private set; }

        public Parcela()
        {
            LimpiarParcela();
        }

        public bool EstaLibre()
        {
            return CodigoCultivo == 0;
        }

        public void Sembrar(int tipoCultivo)
        {
            switch (tipoCultivo)
            {
                case 1:
                    CodigoCultivo = 1;
                    NombreCultivo = "Trigo";
                    MesesCrecimiento = 1;
                    MesesRestantes = 1;
                    IngresoEsperado = 130;
                    break;

                case 2:
                    CodigoCultivo = 2;
                    NombreCultivo = "Repollo";
                    MesesCrecimiento = 2;
                    MesesRestantes = 2;
                    IngresoEsperado = 280;
                    break;

                case 3:
                    CodigoCultivo = 3;
                    NombreCultivo = "Tomate";
                    MesesCrecimiento = 3;
                    MesesRestantes = 3;
                    IngresoEsperado = 450;
                    break;

                case 4:
                    CodigoCultivo = 4;
                    NombreCultivo = "Calabaza";
                    MesesCrecimiento = 4;
                    MesesRestantes = 4;
                    IngresoEsperado = 360;
                    break;

                case 5:
                    CodigoCultivo = 5;
                    NombreCultivo = "Esparrago";
                    MesesCrecimiento = 6;
                    MesesRestantes = 6;
                    IngresoEsperado = 1000;
                    break;

                default:
                    throw new ArgumentException("El cultivo seleccionado no existe.");
            }
        }

        public void AvanzarMes()
        {
            if (!EstaLibre() && MesesRestantes > 0)
            {
                MesesRestantes--;
            }
        }

        public bool ListaParaCosechar()
        {
            return !EstaLibre() && MesesRestantes <= 0;
        }

        public double Cosechar()
        {
            double ingreso = IngresoEsperado;
            LimpiarParcela();
            return ingreso;
        }

        public void LimpiarParcela()
        {
            CodigoCultivo = 0;
            NombreCultivo = "Vacia";
            MesesCrecimiento = 0;
            MesesRestantes = 0;
            IngresoEsperado = 0;
        }

        public string ObtenerEtiquetaMapa()
        {
            switch (CodigoCultivo)
            {
                case 0:
                    return "[LIBRE]";
                case 1:
                    return "[TRIGO]";
                case 2:
                    return "[REP  ]";
                case 3:
                    return "[TOM  ]";
                case 4:
                    return "[CAL  ]";
                case 5:
                    return "[ESP  ]";
                default:
                    return "[?????]";
            }
        }

        public ConsoleColor ObtenerColorMapa()
        {
            switch (CodigoCultivo)
            {
                case 0:
                    return ConsoleColor.DarkGreen;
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

        public string ObtenerDescripcion()
        {
            if (EstaLibre())
            {
                return "Estado: libre\nIngreso esperado: Q0.00";
            }

            return "Estado: ocupada" +
                   "\nCultivo: " + NombreCultivo +
                   "\nMeses de crecimiento: " + MesesCrecimiento +
                   "\nMeses restantes: " + MesesRestantes +
                   "\nIngreso esperado: Q" + IngresoEsperado.ToString("0.00");
        }
    }
}
