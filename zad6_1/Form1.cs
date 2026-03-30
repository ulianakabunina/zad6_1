namespace zad6_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            Book book = new Book();

            // Присваиваем значения
            book.title = txtTitle.Text;
            book.author = txtAuthor.Text;
            book.year = int.Parse(txtYear.Text);

            // Вывод через метод
            string info = $"Название: {book.title}, Автор: {book.author}, Год: {book.year}";
            lblResult.Text = info;

            // Прямой доступ к полям
            MessageBox.Show(
                "Поля по отдельности:\n" +
                "Название: " + book.title + "\n" +
                "Автор: " + book.author + "\n" +
                "Год: " + book.year
            );
        }
    }
}
