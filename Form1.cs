namespace Laboratorio_no._2_Sof_102_Nota_Final
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void CMB_Mostrar_Click(object sender, EventArgs e)
        {
            //realizado por Starlyn Heredia Pichardo 2022-1063

            // Crear Varibales
            string Nombre;
            String Id;

            int PP;
            int SP;
            int EL;
            int AC;
            int EF;

            int NF;

            // INGRESAR LOS DATOS DESDE EL TECLADO
            Nombre = TXT_Nombre.Text;
            Id = TXT_Id.Text;

            PP = Convert.ToInt32(TXT_PP.Text);
            SP = Convert.ToInt32(TXT_SP.Text);
            EL = Convert.ToInt32(TXT_EL.Text);
            AC = Convert.ToInt32(TXT_AC.Text);
            EF = Convert.ToInt32(TXT_EF.Text);

            // Calculos de nota final
            NF = PP + SP + EL + AC + EF;

            // DESPLEGAR RESULTADOS EN SU TEXT  BOX
            MessageBox.Show($"Nombre: {Nombre}\nID: {Id}\nLA NOTA FINAL ES: {NF}");

        }

        private void CMB_Salir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            //realizado por Starlyn Heredia Pichardo 2022-1063
            // Fecha: 01/02/2025 04:29pm
            // Me tomo algo de tiempo ya que no compredia alguna funciones 
        }
    }
}
