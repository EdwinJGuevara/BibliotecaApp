using System;
using System.Windows.Forms;
using BibliotecaApp.Models;

namespace BibliotecaApp
{
    public partial class BookEditForm : Form
    {
        public Book CurrentBook { get; private set; }

        public BookEditForm(Book book = null)
        {
            InitializeComponent();

            if (book != null)
            {
                CurrentBook = book;
                txtTitulo.Text = book.Titulo;
                txtAutor.Text = book.Autor;
                txtISBN.Text = book.ISBN;
                numCopiasTotales.Value = book.CopiasTotales;
            }
            else
            {
                CurrentBook = new Book();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validación simple
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtAutor.Text))
            {
                MessageBox.Show("Debes completar todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Guardar datos en CurrentBook
            CurrentBook.Titulo = txtTitulo.Text;
            CurrentBook.Autor = txtAutor.Text;
            CurrentBook.ISBN = txtISBN.Text;
            CurrentBook.CopiasTotales = (int)numCopiasTotales.Value;
            CurrentBook.CopiasDisponibles = CurrentBook.CopiasTotales;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void BookEditForm_Load(object sender, EventArgs e)
        {

        }
    }
}
