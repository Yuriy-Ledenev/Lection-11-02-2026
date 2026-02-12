namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" && textBox2.Text == "" && textBox3.Text == "" && textBox4.Text == "")
            {
                int res = Class1.result();
                label1.Text = res.ToString();
            }

            if (textBox1.Text != "" && textBox2.Text != "" && textBox3.Text != "" && textBox4.Text != "")
            {

                string res = Class1.result(int.Parse(textBox1.Text), int.Parse(textBox3.Text), int.Parse(textBox4.Text), int.Parse(textBox2.Text));
                label1.Text = res;
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Counter counter1 = new Counter { Value = 58 };
            Counter counter2 = new () { Value = 45 };
            /* bool result = counter1 > counter2;
             richTextBox1.Text+=result;
             int a = 5;
             int b = 19;
             bool result2=a> b;
             int c = a + b;
             richTextBox1.Text += "\n";
             richTextBox1.Text += result2;
             richTextBox1.Text += " ";
             richTextBox1.Text += c;
             richTextBox1.Text += "\n";
             Counter counter3 = counter1 + counter2;
             richTextBox1.Text += counter3.Value;
             richTextBox1.Text += "\n";*/
            /* richTextBox1.Text +=counter1+9;
              if (counter1)
              {
                  richTextBox1.Text += "—чЄтчик 1 не пустой";
              }
              else {
                  richTextBox1.Text += "—чЄтчик 1 пустой";
              }*/
            richTextBox1.Text += counter1.Value;
            richTextBox1.Text += "\n";
            Counter counter3 = ++counter1;
            richTextBox1.Text += counter3.Value;
            richTextBox1.Text += "\n";
            richTextBox1.Text += counter1.Value;
            richTextBox1.Text += "\n";
        }
    }
}
