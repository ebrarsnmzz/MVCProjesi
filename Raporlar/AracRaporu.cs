using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MVCProjesi.Models;

namespace MVCProjesi.Raporlar
{
    public class AracRaporu : IDocument
    {
        private readonly List<Arac> _araclar;
        private readonly int _belgeSayisi;

        public AracRaporu(List<Arac> araclar, int belgeSayisi)
        {
            _araclar = araclar;
            _belgeSayisi = belgeSayisi;
        }

        public DocumentMetadata GetMetadata()
        {
            return DocumentMetadata.Default;
        }

        public DocumentSettings GetSettings()
        {
            return DocumentSettings.Default;
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);

                page.Header().Column(column =>
                {
                    column.Item().Text("ARAÇ KAYIT SİSTEMİ")
                        .FontSize(20)
                        .Bold()
                        .AlignCenter();

                    column.Item().Text("Araç Raporu")
                        .FontSize(16)
                        .AlignCenter();

                    column.Item().Text("Rapor Tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"))
                        .FontSize(10);

                    column.Item().Text("Toplam Belge Sayısı: " + _belgeSayisi)
                        .FontSize(10);
                });

                page.Content().PaddingVertical(15).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(35);
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                        columns.RelativeColumn();
                    });

                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("ID").FontColor(Colors.White).Bold();
                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("Marka").FontColor(Colors.White).Bold();
                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("Model").FontColor(Colors.White).Bold();
                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("Plaka").FontColor(Colors.White).Bold();
                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("Tür").FontColor(Colors.White).Bold();
                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("Durum").FontColor(Colors.White).Bold();
                    });

                    foreach (var arac in _araclar)
                    {
                        table.Cell().Padding(5).Text(arac.AracId.ToString());
                        table.Cell().Padding(5).Text(arac.Marka ?? "");
                        table.Cell().Padding(5).Text(arac.Model ?? "");
                        table.Cell().Padding(5).Text(arac.Plaka ?? "");
                        table.Cell().Padding(5).Text(arac.AracTuru?.AracTuruAdi ?? "");
                        table.Cell().Padding(5).Text(arac.StatusLookup?.DurumAdi ?? "");
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Sayfa ");
                    text.CurrentPageNumber();
                    text.Span(" / ");
                    text.TotalPages();
                });
            });
        }
    }
}