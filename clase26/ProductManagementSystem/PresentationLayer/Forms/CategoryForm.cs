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

        public CategoryForm(ICategoryService categoryService, ICategoryReport categoryReport)
        {
            InitializeComponent();
            _categoryService = categoryService;
            _categoryReport = categoryReport;

            LoadCategoriesData();
            categoriesDataGridView.CellClick += categoriesDataGridView_CellClick;
        }

        private void categoriesDataGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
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
                LoadCategoriesData ();
            }
            else
            {
                string search = searchTextBox.Text;
                var categories = _categoryService.SearchCategories(search);
                categoriesDataGridView.DataSource = categories;
            }
        }
    }
}
