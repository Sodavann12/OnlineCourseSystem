using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using OnlineCourseSystem.Data;
using OnlineCourseSystem.Models;

namespace OnlineCourseSystem.Forms
{
    public partial class frmCategory : Form
    {
        private readonly CategoryRepository _categoryRepo = new CategoryRepository();
        private int _selectedId = 0;

        public frmCategory()
        {
            InitializeComponent();
        }

        private void frmCategory_Load(object sender, EventArgs e)
        {
            LoadCategories();
            ClearForm();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                _categoryRepo.Add(ReadForm());
                LoadCategories();
                ClearForm();
                MessageBox.Show("Category added.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Click a category in the list first.");
                return;
            }
            try
            {
                _categoryRepo.Update(ReadForm());
                LoadCategories();
                ClearForm();
                MessageBox.Show("Category updated.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Click a category in the list first.");
                return;
            }
            if (MessageBox.Show("Delete this category?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                _categoryRepo.Delete(_selectedId);
                LoadCategories();
                ClearForm();
                MessageBox.Show("Category deleted.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("This category is still used by one or more courses, so it cannot be deleted.");
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                dgvCategories.DataSource = keyword.Length == 0
                    ? _categoryRepo.GetAll()
                    : _categoryRepo.Search(keyword);
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCategories();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvCategories.Rows[e.RowIndex];

            _selectedId = Convert.ToInt32(row.Cells["CategoryID"].Value);
            txtCategoryName.Text = row.Cells["CategoryName"].Value.ToString();
        }

        private void LoadCategories()
        {
            dgvCategories.DataSource = _categoryRepo.GetAll();
        }

        private Category ReadForm()
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
                throw new ArgumentException("Category name is required.");

            return new Category
            {
                CategoryID = _selectedId,
                CategoryName = txtCategoryName.Text.Trim()
            };
        }

        private void ClearForm()
        {
            _selectedId = 0;
            txtCategoryName.Clear();
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}