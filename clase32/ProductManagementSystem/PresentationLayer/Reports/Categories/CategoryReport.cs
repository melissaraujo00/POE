using BusinessLayer.Services;
using Microsoft.IdentityModel.Tokens;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayer.Reports.Categories
{
    public class CategoryReport : ICategoryReport
    {

        private readonly ICategoryService _categoryService;

        public CategoryReport(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public void GenerateReport()
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(1, Unit.Centimetre);
                    page.Size(PageSizes.A4);

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);

                });
            });

            document.GeneratePdfAndShow();
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.ConstantItem(75).Height(50).Text($"{DateTime.Now.ToShortDateString()}");

                row.ConstantItem(375)
                    .Height(50)
                    .Text("Reporte de Categorias")
                    .AlignCenter()
                    .FontSize(18)
                    .BackgroundColor(Colors.Blue.Medium)
                    .FontColor(Colors.White);

                row.ConstantItem(50).Height(50).Placeholder();
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.PaddingVertical(40).Column(column =>
            {
                column.Spacing(5);

                column.Item().Element(ComposeTable);
            });
        }

        private void ComposeTable(IContainer container)
        {
            container.Table(table =>
            {
                // step 1
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(); //Id de la categoria
                    columns.RelativeColumn(); //Nombre de la categoria

                });

                // step 2
                table.Header(header =>
                {
                    header.Cell().Element(CellStyle).Text("ID");
                    header.Cell().Element(CellStyle).Text("Categoria");

                    static IContainer CellStyle(IContainer container)
                    {
                        return container
                            .DefaultTextStyle(x => x.SemiBold())
                            .PaddingVertical(5)
                            .BorderBottom(1)
                            .BorderColor(Colors.Black);
                    }
                });

                var categories = _categoryService.GetAllCategories();

                // step 3
                foreach (var item in categories)
                {
                    table.Cell().Element(CellStyle).Text($"{item.Id}");
                    table.Cell().Element(CellStyle).Text($"{item.CategoryName}");

                    static IContainer CellStyle(IContainer container)
                    {
                        return container
                                .BorderBottom(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .PaddingVertical(5);
                    }
                }
            });
        }
    }
}
