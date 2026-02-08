using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace Restoran_Sistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        OleDbConnection connet = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\Users\\Erdem\\Documents\\RestoranSistemi1.mdb");
        OleDbCommand cmd = new OleDbCommand();
        OleDbDataReader read;
        string pizza;
        int price;
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || comboBox1.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Boş alanları doldurunuz.");
            }
            else
            {
                if (comboBox1.SelectedIndex == 0)
                {
                    pizza = "Pepperoni";
                    price = 250;
                }
                else if (comboBox1.SelectedIndex == 1)
                {
                    pizza = "Margarita";
                    price = 300;
                }
                else
                {
                    pizza = "Karışık";
                    price = 350;
                }

                connet.Open();
                cmd.Connection = connet;
                cmd.CommandText = ($"INSERT INTO Restoran (AD, SOYAD, PİZZA, TELEFON, ADRES, ÜCRET)" + $"VALUES ('{textBox1.Text}', '{textBox2.Text}', '{pizza}', '{textBox3.Text}', '{textBox4.Text}', '{price}')");
                cmd.ExecuteNonQuery();
                connet.Close();

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                comboBox1.SelectedItem = null;

            }
        }

        private void verilerigöster()
        {
            listView1.Items.Clear();
            connet.Open();
            cmd.Connection = connet;

            cmd.CommandText = "SELECT * FROM Restoran";
            read = cmd.ExecuteReader();

            while (read.Read())
            {
                ListViewItem entry = new ListViewItem();
                entry.Text = read["SIRA"].ToString();
                entry.SubItems.Add(read["AD"].ToString());
                entry.SubItems.Add(read["SOYAD"].ToString());
                entry.SubItems.Add(read["PİZZA"].ToString());
                entry.SubItems.Add(read["TELEFON"].ToString());
                entry.SubItems.Add(read["ADRES"].ToString());
                entry.SubItems.Add(read["ÜCRET"].ToString());

                listView1.Items.Add(entry);
            }
            connet.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            verilerigöster();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            connet.Open();
            cmd.Connection = connet;
            cmd.CommandText = "DELETE FROM Restoran WHERE SIRA= " + textBox5.Text;
            cmd.ExecuteNonQuery();
           
            connet.Close();
            textBox5.Clear();
            verilerigöster();           
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || comboBox1.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Boş alanları doldurunuz.");
            }
            else
            {
                if (comboBox1.SelectedIndex == 0)
                {
                    pizza = "Pepperoni";
                    price = 250;
                }
                else if (comboBox1.SelectedIndex == 1)
                {
                    pizza = "Margarita";
                    price = 300;
                }
                else
                {
                    pizza = "Karışık";
                    price = 350;
                }

                connet.Open();
                cmd.Connection = connet;
                cmd.CommandText = "UPDATE Restoran SET AD= '" + textBox1.Text + "', SOYAD= '" + textBox2.Text + "', PİZZA= '" + pizza + "', ADRES= '" + textBox4.Text + "', ÜCRET= '" + price + "' WHERE TELEFON= '" + textBox3.Text + "'";
                cmd.ExecuteNonQuery();

                connet.Close();
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
                comboBox1.SelectedItem = null;
                verilerigöster();

            }
        }
    }
}
