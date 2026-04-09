using System;

namespace DealerSystem.Helpers
{
    public static class NumeroALetras
    {
        public static string Convertir(decimal numero)
        {
            long entero = (long)Math.Floor(numero);

            string letras = NumeroALetrasEntero(entero);

            return letras + " PESOS DOMINICANOS";
        }

        private static string NumeroALetrasEntero(long valor)
        {
            if (valor == 0)
                return "CERO";

            if (valor < 0)
                return "MENOS " + NumeroALetrasEntero(Math.Abs(valor));

            string resultado = "";

            if ((valor / 1000000) > 0)
            {
                if (valor / 1000000 == 1)
                    resultado += "UN MILLÓN ";
                else
                    resultado += NumeroALetrasEntero(valor / 1000000) + " MILLONES ";

                valor %= 1000000;
            }

            if ((valor / 1000) > 0)
            {
                if (valor / 1000 == 1)
                    resultado += "MIL ";
                else
                    resultado += NumeroALetrasEntero(valor / 1000) + " MIL ";

                valor %= 1000;
            }

            if ((valor / 100) > 0)
            {
                string[] centenas =
                {
                    "",
                    "CIENTO",
                    "DOSCIENTOS",
                    "TRESCIENTOS",
                    "CUATROCIENTOS",
                    "QUINIENTOS",
                    "SEISCIENTOS",
                    "SETECIENTOS",
                    "OCHOCIENTOS",
                    "NOVECIENTOS"
                };

                if (valor == 100)
                    resultado += "CIEN ";
                else
                    resultado += centenas[valor / 100] + " ";

                valor %= 100;
            }

            if (valor > 0)
            {
                string[] unidades =
                {
                    "",
                    "UNO",
                    "DOS",
                    "TRES",
                    "CUATRO",
                    "CINCO",
                    "SEIS",
                    "SIETE",
                    "OCHO",
                    "NUEVE",
                    "DIEZ",
                    "ONCE",
                    "DOCE",
                    "TRECE",
                    "CATORCE",
                    "QUINCE",
                    "DIECISEIS",
                    "DIECISIETE",
                    "DIECIOCHO",
                    "DIECINUEVE"
                };

                string[] decenas =
                {
                    "",
                    "",
                    "VEINTE",
                    "TREINTA",
                    "CUARENTA",
                    "CINCUENTA",
                    "SESENTA",
                    "SETENTA",
                    "OCHENTA",
                    "NOVENTA"
                };

                if (valor < 20)
                {
                    resultado += unidades[valor];
                }
                else
                {
                    resultado += decenas[valor / 10];

                    if ((valor % 10) > 0)
                        resultado += " Y " + unidades[valor % 10];
                }
            }

            return resultado.Trim();
        }
    }
}