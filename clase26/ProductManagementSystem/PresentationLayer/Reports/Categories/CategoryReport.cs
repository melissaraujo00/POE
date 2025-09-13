using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using BusinessLayer.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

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
                row.ConstantItem(30).Height(50).Text($"{DateTime.Now.ToShortDateString()}");

                row.ConstantItem(360)
                    .Height(50)
                    .Text("Reporte de Categorias")
                    .FontSize(18)
                    .AlignCenter()
                    .BackgroundColor(Colors.Blue.Medium)
                    .FontColor(Colors.White);

                row.ConstantItem(100).Height(50).Placeholder();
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

                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                // step 2
                table.Header(header =>
                {
                    header.Cell().Element(CellStyle).Text("Id");
                    header.Cell().Element(CellStyle).Text("Categoria");

                    static IContainer CellStyle(IContainer container)
                    {
                        return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                    }
                });

                var categorias = _categoryService.GetAllCategories();
                // step 3
                foreach (var item in categorias)
                {
                    table.Cell().Element(CellStyle).Text($"{item.Id}");
                    table.Cell().Element(CellStyle).Text($"{item.CategoryName}");

                    static IContainer CellStyle(IContainer container)
                    {
                        return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                    }
                }
            });


        }
    }
}
