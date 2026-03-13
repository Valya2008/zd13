using System;
using System.Windows.Forms;
using System.Xml.Linq;
using zd13;

namespace zd13
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddVisitor_Click(object sender, EventArgs e)
        {
            // проверяем, ввел ли пользователь имя
            string inputName = txtName.Text;
            if (string.IsNullOrWhiteSpace(inputName))
            {
                MessageBox.Show("Введите имя гостя!");
                return;
            }

            // создаем новый объект класса визитор
            Visitor newVisitor = new Visitor(inputName);

            lstVisitors.Items.Add(newVisitor.PrintInfo());

            // 4. вызываем статический метод 
            lblTotal.Text = Visitor.ShowTotalVisitors();

            // чистим поле ввода для следующего гостя
            txtName.Clear();
            txtName.Focus();
        }
    }
}