using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BibliotecaApp.Data;
using BibliotecaApp.Models;
using BibliotecaApp.Services;

namespace BibliotecaApp
{
    public partial class Form1 : Form
    {
        private DataStore<Book> bookStore;
        private DataStore<Usuario> userStore;
        private DataStore<Prestamo> loanStore;
        private LibraryService service;

        public Form1()
        {
            InitializeComponent();

            // Inicializar repositorios y servicio
            bookStore = new DataStore<Book>("books.json");
            userStore = new DataStore<Usuario>("users.json");
            loanStore = new DataStore<Prestamo>("loans.json");
            service = new LibraryService(bookStore, userStore, loanStore);

            // Cargar vista inicial
            LoadBooksView();
            RefreshChart();
        }

        private void LoadBooksView()
        {
            dataGridView1.DataSource = service.GetAllBooks().ToList();
        }

        private void RefreshChart()
        {
            chart1.Series.Clear();

            var series = new Series("Libros más prestados")
            {
                ChartType = SeriesChartType.Column
            };

            foreach (var b in service.GetTopLibrosPrestados(5))
            {
                series.Points.AddXY(b.Titulo, b.VecesPrestado);
            }

            chart1.Series.Add(series);
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadBooksView();
            RefreshChart();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            var form = new BookEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                service.AddBook(form.CurrentBook);
                LoadBooksView();
                RefreshChart();
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            var book = (Book)dataGridView1.CurrentRow.DataBoundItem;
            var form = new BookEditForm(book);

            if (form.ShowDialog() == DialogResult.OK)
            {
                bookStore.Update(form.CurrentBook);
                LoadBooksView();
                RefreshChart();
            }
        }

    }
}


