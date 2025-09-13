using BusinessLayer.Notifications;
using BusinessLayer.Services;
using CommonLayer.Entities;
using Microsoft.IdentityModel.Tokens;
using PresentationLayer.Reports.Categories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Forms
{
    public partial class CategoryForm : Form
    {
        private readonly ICategoryService _categoryService;
        private readonly ICategoryReport _categoryReport;
        private readonly IEmailNotification _emailNotification;

        public CategoryForm(ICategoryService categoryService, ICategoryReport categoryReport, IEmailNotification emailNotification)
        {
            InitializeComponent();
            _categoryService = categoryService;

            _categoryReport = categoryReport;

            _emailNotification = emailNotification;

            LoadCategoriesData();

            categoriesDataGridView.CellClick += CategoriesDataGridView_CellClick;
            _categoryReport = categoryReport;
        }

        private void CategoriesDataGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                nameTextBox.Text = categoriesDataGridView.CurrentRow.Cells[1].Value.ToString();
            }
            else
            {
                MessageBox.Show("Debe seleccionar una fila");
            }
        }

        public void LoadCategoriesData()
        {
            categoriesDataGridView.DataSource = _categoryService.GetAllCategories();
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            var category = new Category
            {
                CategoryName = nameTextBox.Text
            };

            _categoryService.AddCategory(category);

            

            var email = new EmailSetting
            {
                EmailTo = "juanperez@gmail.com",
                ReceiverName = "Juan Perez",
                subject = "Nueva categoria Agregada",
                Body = "Felicidades agregaste correctamente la categoria"
            };

            _emailNotification.SendEmail(email);

            LoadCategoriesData();
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            var category = new Category
            {
                Id = Convert.ToInt32(categoriesDataGridView.CurrentRow.Cells[0].Value.ToString()),
                CategoryName = nameTextBox.Text
            };

            _categoryService.EditCategory(category);

            LoadCategoriesData();
        }

        private void categoriesReportButton_Click(object sender, EventArgs e)
        {
            _categoryReport.GenerateReport();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            if (searchTextBox.Text.IsNullOrEmpty())
            {
                LoadCategoriesData();
            }
            else
            {
                string search = searchTextBox.Text;
                var categories = _categoryService.SearchCategories(search);
                categoriesDataGridView.DataSource = categories;
            }
        }

        private void filterButton_Click(object sender, EventArgs e)
        {
            var startDate = startDateTimePicker.Value;
            var endDate = endDateTimePicker.Value;

            var categories = _categoryService.GetCategoriesFilterByDates(startDate, endDate);
            categoriesDataGridView.DataSource = categories;
        }

        private void loadCategoriesButton_Click(object sender, EventArgs e)
        {
            LoadCategoriesData();
        }
    }
}
