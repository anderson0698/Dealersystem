using DealerSystem.Models;
using DealerSystem.Helpers;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout.Borders;
using iText.Kernel.Font;
using iText.IO.Font.Constants;

namespace DealerSystem.Services
{
    public class ContratoService
    {
        string carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/documentos");

        // ======================================
        // GENERAR TODOS LOS DOCUMENTOS
        // ======================================

        public void GenerarTodos(Compradores comprador, Vehiculos vehiculo, decimal precio, string banco)
        {
            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            GenerarContratoVenta(comprador, vehiculo, precio);
            GenerarPagare(comprador, vehiculo, precio);
            GenerarCartaBanco(comprador, vehiculo, precio, banco);
            GenerarDescargo(comprador, vehiculo);
        }

        // ======================================
        // CONTRATO DE VENTA
        // ======================================

        public void GenerarContratoVenta(Compradores comprador, Vehiculos vehiculo, decimal precio)
        {
            string fecha = DateTime.Now.ToString("yyyyMMdd");
            string cliente = comprador.Nombre.Replace(" ", "");
            string modelo = vehiculo.Modelo.Replace(" ", "");

            string ruta = Path.Combine(carpeta, $"Contrato_{cliente}_{modelo}_{fecha}.pdf");

            using (PdfWriter writer = new PdfWriter(ruta))
            using (PdfDocument pdf = new PdfDocument(writer))
            using (Document doc = new Document(pdf))
            {
                PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                Paragraph titulo = new Paragraph("ACTO DE VENTA DE VEHÍCULO")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(16)
                    .SetFont(boldFont);

                doc.Add(titulo);
                doc.Add(new Paragraph("\n"));

                string texto = $@"
Comprador: {comprador.Nombre}
Cedula: {comprador.Cedula}
Dirección: {comprador.Direccion}

EL VENDEDOR vende, cede y transfiere el siguiente vehículo:
";

                doc.Add(new Paragraph(texto).SetTextAlignment(TextAlignment.JUSTIFIED));

                AgregarDatosVehiculo(doc, vehiculo);

                doc.Add(new Paragraph("\n"));

                doc.Add(new Paragraph($"Precio del vehículo: RD$ {precio:N2}")
                    .SetFont(boldFont));

                doc.Add(new Paragraph($@"
MONTO EN LETRAS:
{NumeroALetras.Convertir(precio)} PESOS DOMINICANOS
").SetTextAlignment(TextAlignment.JUSTIFIED));

                doc.Add(new Paragraph("\n\n"));

                AgregarFirmas(doc);
            }
        }

        // ======================================
        // PAGARE
        // ======================================

        public void GenerarPagare(Compradores comprador, Vehiculos vehiculo, decimal precio)
        {
            string fecha = DateTime.Now.ToString("yyyyMMdd");
            string cliente = comprador.Nombre.Replace(" ", "");
            string modelo = vehiculo.Modelo.Replace(" ", "");

            string ruta = Path.Combine(carpeta, $"Pagare_{cliente}_{modelo}_{fecha}.pdf");

            using (PdfWriter writer = new PdfWriter(ruta))
            using (PdfDocument pdf = new PdfDocument(writer))
            using (Document doc = new Document(pdf))
            {
                PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                Paragraph titulo = new Paragraph("PAGARE NOTARIAL")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(16)
                    .SetFont(boldFont);

                doc.Add(titulo);

                string texto = $@"
Yo {comprador.Nombre}

Cedula: {comprador.Cedula}

Reconozco deber a HAP AUTO IMPORT S.R.L.

La suma de:

RD$ {precio:N2}

MONTO EN LETRAS:

{NumeroALetras.Convertir(precio)} PESOS DOMINICANOS

Vehículo financiado:
";

                doc.Add(new Paragraph(texto).SetTextAlignment(TextAlignment.JUSTIFIED));

                AgregarDatosVehiculo(doc, vehiculo);

                doc.Add(new Paragraph("\n\n"));

                AgregarFirmas(doc);
            }
        }

        // ======================================
        // CARTA BANCO
        // ======================================

        public void GenerarCartaBanco(Compradores comprador, Vehiculos vehiculo, decimal precio, string banco)
        {
            string fecha = DateTime.Now.ToString("yyyyMMdd");
            string cliente = comprador.Nombre.Replace(" ", "");
            string modelo = vehiculo.Modelo.Replace(" ", "");

            string ruta = Path.Combine(carpeta, $"CartaBanco_{cliente}_{modelo}_{fecha}.pdf");

            using (PdfWriter writer = new PdfWriter(ruta))
            using (PdfDocument pdf = new PdfDocument(writer))
            using (Document doc = new Document(pdf))
            {
                PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                doc.Add(new Paragraph("Santo Domingo, República Dominicana")
                    .SetTextAlignment(TextAlignment.RIGHT));

                doc.Add(new Paragraph("\n"));

                doc.Add(new Paragraph("SEÑORES:").SetFont(boldFont));
                doc.Add(new Paragraph(banco).SetFont(boldFont));

                doc.Add(new Paragraph("\n"));

                string texto = $@"
HAP AUTO IMPORT S.R.L., RNC 132-46995-1, emitimos la presente
solicitud por nuestro cliente:

{comprador.Nombre}
Cédula: {comprador.Cedula}

del vehículo detallado a continuación:
";

                doc.Add(new Paragraph(texto).SetTextAlignment(TextAlignment.JUSTIFIED));

                AgregarDatosVehiculo(doc, vehiculo);

                doc.Add(new Paragraph("\n"));

                doc.Add(new Paragraph($"Este vehículo está valorado en RD$ {precio:N2}")
                    .SetFont(boldFont));

                doc.Add(new Paragraph("\n\n"));

                doc.Add(new Paragraph("____________________________"));
                doc.Add(new Paragraph("HANSEL A. PEREZ MARCANO"));
                doc.Add(new Paragraph("GERENTE"));
            }
        }

        // ======================================
        // DESCARGO
        // ======================================

        public void GenerarDescargo(Compradores comprador, Vehiculos vehiculo)
        {
            string fecha = DateTime.Now.ToString("yyyyMMdd");
            string cliente = comprador.Nombre.Replace(" ", "");
            string modelo = vehiculo.Modelo.Replace(" ", "");

            string ruta = Path.Combine(carpeta, $"Descargo_{cliente}_{modelo}_{fecha}.pdf");

            using (PdfWriter writer = new PdfWriter(ruta))
            using (PdfDocument pdf = new PdfDocument(writer))
            using (Document doc = new Document(pdf))
            {
                PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                Paragraph titulo = new Paragraph("FORMULARIO DE DESCARGO")
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetFontSize(16)
                    .SetFont(boldFont);

                doc.Add(titulo);

                string texto = $@"
Yo {comprador.Nombre}

Cedula: {comprador.Cedula}

Declaro haber recibido el vehículo:
";

                doc.Add(new Paragraph(texto).SetTextAlignment(TextAlignment.JUSTIFIED));

                AgregarDatosVehiculo(doc, vehiculo);

                doc.Add(new Paragraph(@"
Acepto las condiciones actuales del vehículo y libero
a la empresa de cualquier responsabilidad.
").SetTextAlignment(TextAlignment.JUSTIFIED));

                doc.Add(new Paragraph("\n\n"));

                doc.Add(new Paragraph("____________________________"));
                doc.Add(new Paragraph(comprador.Nombre));
                doc.Add(new Paragraph("FIRMA DEL CLIENTE"));
            }
        }

        // ======================================
        // TABLA VEHICULO
        // ======================================

        public void AgregarDatosVehiculo(Document doc, Vehiculos vehiculo)
        {
            Table tabla = new Table(UnitValue.CreatePercentArray(2)).UseAllAvailableWidth();

            tabla.AddCell("Marca");
            tabla.AddCell(vehiculo.Marca);

            tabla.AddCell("Modelo");
            tabla.AddCell(vehiculo.Modelo);

            tabla.AddCell("Año");
            tabla.AddCell(vehiculo.Anio.ToString());

            tabla.AddCell("Color");
            tabla.AddCell(vehiculo.Color);

            tabla.AddCell("Placa");
            tabla.AddCell(vehiculo.Placa);

            tabla.AddCell("Chasis");
            tabla.AddCell(vehiculo.Chasis);

            doc.Add(tabla);
        }

        // ======================================
        // FIRMAS
        // ======================================

        public void AgregarFirmas(Document doc)
        {
            Table firmas = new Table(UnitValue.CreatePercentArray(2)).UseAllAvailableWidth();

            firmas.AddCell(new Cell()
                .Add(new Paragraph("________________________"))
                .SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.CENTER));

            firmas.AddCell(new Cell()
                .Add(new Paragraph("________________________"))
                .SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.CENTER));

            firmas.AddCell(new Cell()
                .Add(new Paragraph("VENDEDOR"))
                .SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.CENTER));

            firmas.AddCell(new Cell()
                .Add(new Paragraph("COMPRADOR"))
                .SetBorder(Border.NO_BORDER)
                .SetTextAlignment(TextAlignment.CENTER));

            doc.Add(firmas);
        }
    }
}