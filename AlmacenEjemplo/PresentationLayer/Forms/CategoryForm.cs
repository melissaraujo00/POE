using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BusinessLayer.Services;
using CommonLayer.Entities;
using FluentValidation.Results;
using PresentationLayer.Validations;

namespace PresentationLayer.Forms
{
    public partial class CategoryForm : Form
    {
        private CategoryService _categoryService;

        bool isEditing = false;

        public CategoryForm()
        {
            InitializeComponent();
            _categoryService = new CategoryService();

            LoadCategoryData();
        }
        public void cleanParamenters()
        {
            nameCategoryTextBox.Clear();
            descriptionTextBox.Clear();
            nameCategoryTextBox.Focus();
        }

        public void LoadCategoryData()
        {
            CategoryDataGridView.DataSource = _categoryService.GetAllCategory();
        }
        private void DisplayValidationErrors(ValidationResult result)
        {
            errorProvider.Clear();

            foreach (var error in result.Errors)
            {
                switch (error.PropertyName)
                {
                    case nameof(Category.nameCategory):
                        errorProvider.SetError(nameCategoryTextBox, error.ErrorMessage);
                        nameCategoryErrorProvide.Text = error.ErrorMessage;
                        break;
                    case nameof(Category.description):
                        errorProvider.SetError(descriptionTextBox, error.ErrorMessage);
                        descriptionErrorProvide.Text = error.ErrorMessage;
                        break;
                    default:
                        Console.WriteLine($"Error en un campo no reconocido: {error.PropertyName}");
                        break;
                }
            }
        }


        private void saveCategoryButton_Click(object sender, EventArgs e)
        {
            if (isEditing)
            {
                Category category = new Category();
                category.nameCategory = nameCategoryTextBox.Text;
                category.description = descriptionTextBox.Text;
                category.IdCategoria = int.Parse(CategoryDataGridView.CurrentRow.Cells[0].Value.ToString());

                _categoryService.UpdateCategory(category);
                LoadCategoryData();
                cleanParamenters();

                isEditing = false;
            }
            else
            {
                Category category = new Category();
                category.nameCategory = nameCategoryTextBox.Text;
                category.description = descriptionTextBox.Text;
                category.IdCategoria = int.Parse(CategoryDataGridView.CurrentRow.Cells[0].Value.ToString());


                CategoryValidator categoryValidator = new CategoryValidator();
                ValidationResult result = categoryValidator.Validate(category);

                if (!result.IsValid)
                {
                    DisplayValidationErrors(result);
                }
                else
                {

                    _categoryService.AddCategory(category);
                    LoadCategoryData();
                }
            }
        }

        private void updateCategoryButton_Click(object sender, EventArgs e)
        {
            if (CategoryDataGridView.SelectedRows.Count > 0)
            {
                nameCategoryTextBox.Text = CategoryDataGridView.CurrentRow.Cells[1].Value.ToString();
                descriptionTextBox.Text = CategoryDataGridView.CurrentRow.Cells[2].Value.ToString();

                isEditing = true;
            }
            else
            {
                MessageBox.Show("Debe de seleccionar una fila antes de editar");
            }
        }

        private void deleteCategoryButton_Click(object sender, EventArgs e)
        {
            if (CategoryDataGridView.SelectedRows.Count < 1)
            {
                MessageBox.Show("Debe de Seleccionar una fila antes de elimnarlo", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                var deleteConfirm = new DialogResult();

                deleteConfirm = MessageBox.Show("Esta seguro que desea eliminar el dato?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (deleteConfirm == DialogResult.Yes)
                {
                    int id = int.Parse(CategoryDataGridView.CurrentRow.Cells[0].Value.ToString());
                    _categoryService.DeleteCategory(id);
                    LoadCategoryData();
                }
            }
        }
    }
}
