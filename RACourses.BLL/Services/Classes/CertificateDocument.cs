using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RACourses.BLL.Services.Classes
{
    public class CertificateDocument : IDocument
    {
        private readonly string studentName;
        private readonly string courseName;
        private readonly DateTime issuedAt;

        public CertificateDocument(string studentName, string courseName, DateTime issuedAt)
        {
            this.studentName = studentName;
            this.courseName = courseName;
            this.issuedAt = issuedAt;
            QuestPDF.Settings.License = LicenseType.Community;
        }
        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(50);
                page.Size(PageSizes.A4);
                page.Content().Column(column =>
                {
                    column.Item().Text("RACourses")
                           .FontSize(24)
                           .Bold()
                           .AlignCenter();
                    column.Item().Text("Certificate of Completion")
                        .FontSize(30)
                        .Bold()
                        .AlignCenter();

                    column.Item().Text($"This is to certify that")
                        .FontSize(16)
                        .AlignCenter();

                    column.Item().Text(studentName)
                        .FontSize(24)
                        .Bold()
                        .FontColor(Colors.Blue.Medium)
                        .AlignCenter();

                    column.Item().Text($"has successfully completed the course")
                        .FontSize(16)
                        .AlignCenter();

                    column.Item().Text(courseName)
                        .FontSize(20)
                        .Bold()
                        .AlignCenter();

                    column.Item().Text($"Issued on: {issuedAt:dd MMMM yyyy}")
                        .FontSize(14)
                        .AlignCenter();
                });
            });
        }
    }
}
