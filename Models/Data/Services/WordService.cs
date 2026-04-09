using System;
using System.IO;
using DealerSystem.Models;
using Novacode;

namespace DealerSystem.Services
{
    public class WordService
    {
        // =========================
        // 📄 ACTO DE VENTA
        // =========================
        public byte[] GenerarActoVenta(string ruta, Ventas venta)
        {
            using var doc = DocX.Load(ruta);
            Reemplazar(doc, venta);
            return Guardar(doc);
        }

        // =========================
        // 📄 PAGARÉ
        // =========================
        public byte[] GenerarPagare(string ruta, Ventas venta)
        {
            using var doc = DocX.Load(ruta);
            Reemplazar(doc, venta);
            return Guardar(doc);
        }

        // =========================
        // 📄 CARTA BANCO
        // =========================
        public byte[] GenerarCartaBanco(string ruta, Ventas venta)
        {
            using var doc = DocX.Load(ruta);
            Reemplazar(doc, venta);
            return Guardar(doc);
        }

        // =========================
        // 📄 DESCARGO
        // =========================
        public byte[] GenerarDescargo(string ruta, Ventas venta)
        {
            using var doc = DocX.Load(ruta);
            Reemplazar(doc, venta);
            return Guardar(doc);
        }

        // =========================
        // 🔥 REEMPLAZO INTELIGENTE
        // =========================
        private void Reemplazar(DocX doc, Ventas venta)
        {
            var comprador = venta.Comprador;
            var vehiculo = venta.Vehiculo;

            // =========================
            // 👤 COMPRADOR
            // =========================
            doc.ReplaceText("{NOMBRE_COMPRADOR}", comprador?.Nombre ?? "");
            doc.ReplaceText("{CEDULA_COMPRADOR}", comprador?.Cedula ?? "");
            doc.ReplaceText("{DIRECCION_COMPRADOR}", comprador?.Direccion ?? "");

            doc.ReplaceText("{GENERO_COMPRADOR}",
                comprador?.Sexo == "F" ? "LA SRA." : "EL SR.");

            // =========================
            // 🚗 VEHÍCULO
            // =========================
            doc.ReplaceText("{TIPO}", vehiculo?.Tipo ?? "");
            doc.ReplaceText("{MARCA}", vehiculo?.Marca ?? "");
            doc.ReplaceText("{MODELO}", vehiculo?.Modelo ?? "");
            doc.ReplaceText("{ANO}", vehiculo != null ? vehiculo.Anio.ToString() : "");
            doc.ReplaceText("{COLOR}", vehiculo?.Color ?? "");
            doc.ReplaceText("{PLACA}", vehiculo?.Placa ?? "");
            doc.ReplaceText("{CHASIS}", vehiculo?.Chasis ?? "");

            // =========================
            // 💰 MONTO
            // =========================
            doc.ReplaceText("{MONTO_NUMERO}", venta.Total.ToString("C"));
            doc.ReplaceText("{MONTO_LETRAS}", venta.Total.ToString("C")); // 🔥 listo (mejorable luego)

            // =========================
            // 📅 FECHA
            // =========================
            var fecha = DateTime.Now;

            doc.ReplaceText("{CIUDAD}", "Santo Domingo");
            doc.ReplaceText("{DIA}", fecha.Day.ToString());
            doc.ReplaceText("{MES}", fecha.ToString("MMMM"));
            doc.ReplaceText("{ANO_ACTUAL}", fecha.Year.ToString());

            // =========================
            // 🏢 EMPRESA
            // =========================
            doc.ReplaceText("{RNC_EMPRESA}", "132-46995-1");
            doc.ReplaceText("{DIRECCION_EMPRESA}", "C/Mazonería #43 Esq. Curazao, Santo Domingo Este");
            doc.ReplaceText("{NOMBRE_VENDEDOR}", "HANSEL A. PEREZ MARCANO");
            doc.ReplaceText("{CEDULA_VENDEDOR}", "001-1681741-2");
            doc.ReplaceText("{CIUDAD_EMPRESA}", "Santo Domingo");
        }

        // =========================
        // 💾 GUARDAR
        // =========================
        private byte[] Guardar(DocX doc)
        {
            using var ms = new MemoryStream();
            doc.SaveAs(ms);
            return ms.ToArray();
        }
    }
}