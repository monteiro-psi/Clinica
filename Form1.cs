using static clinica.Form1;

namespace clinica
{
    public partial class Form1 : Form
    {
        public struct Client
        {
            public string name;
            public string medic;
            public string nus;
            public string phone;
            public string household;
        }
        Queue<Client> clients = new Queue<Client>();
        int count = 0;
        int pessoasAtendidas = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            tabControl1.SelectedIndex = 1;
            foreach (var client in clients)
            {
                listBox1.Items.Add(client.name);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "" || richTextBox2.Text == "" || richTextBox3.Text == "" || richTextBox4.Text == "" || richTextBox5.Text == "")
            {
                MessageBox.Show("Preenche todos os campos.");
            }
            else
            {
                if (count == 15)
                {
                    MessageBox.Show("Máximo de clientes na sala de espera atingido.");
                }
                else
                {
                    Client client = new Client();
                    client.name = richTextBox1.Text;
                    client.medic = richTextBox5.Text;
                    client.nus = richTextBox3.Text;
                    client.phone = richTextBox4.Text;
                    client.household = richTextBox2.Text;
                    clients.Enqueue(client);
                    count++;
                }
                label8.Text = "Número de clientes na sala de espera: " + count;
                richTextBox1.Text = "";
                richTextBox5.Text = "";
                richTextBox3.Text = "";
                richTextBox4.Text = "";
                richTextBox2.Text = "";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (pessoasAtendidas == 50)
            {
                MessageBox.Show("O máximo de pessoas atendidas por dia foi atingido.");
            }
            else
            {
                if (clients.Count == 0)
                {
                    MessageBox.Show("Não há clientes na sala de espera.");
                    return;
                }
                else
                {
                    clients.Dequeue();
                    listBox1.Items.Clear();
                    foreach (var client in clients)
                    {
                        listBox1.Items.Add(client.name);
                    }
                    pessoasAtendidas++;
                    count--;
                }
                label8.Text = "Número de clientes na sala de espera: " + count;
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
