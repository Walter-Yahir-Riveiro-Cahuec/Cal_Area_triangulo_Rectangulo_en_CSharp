namespace Cál_Área_Triángulo_Rectángulo_en_C_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_cal_Click(object sender, EventArgs e)
        {
            double baseTriangulo = 0,
                   alturaTriangulo = 0,
                   area;

            bool baseEsNumero = double.TryParse(txt_base.Text, out baseTriangulo);

            bool alturaEsNumero = double.TryParse(txt_altura.Text, out alturaTriangulo);

            if (baseEsNumero && alturaEsNumero && baseTriangulo > 0 && alturaTriangulo > 0)
            {
                area = (baseTriangulo * alturaTriangulo) / 2;

                lb_res.Text = "El  área del triángulo es: " + area.ToString();
            }
            else
            {
                MessageBox.Show("Por favor ingrese valores numéricos positivos válidos para la base y la altura.");
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void txt_altura_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
