using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TZ_forms
{
    public partial class Form1 : Form
    {
        List<Character> characters = new List<Character>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;

            listView1.Columns.Add("Index");
            listView1.Columns.Add("FullName");
            listView1.Columns.Add("Nickname");
            listView1.Columns.Add("House");
            listView1.Columns.Add("Birthdate");

            Karakterbet();

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            var selected = (Character)listView1.SelectedItems[0].Tag;

            Gyerekekbet(selected);
            Spellsbet(selected);
            Kepbet(selected.ImageUrl);
        }
        private void Karakterbet()
        {
            string connStr = "server=localhost;user=root;password=;database=harrypotter";

            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();

                var cmd = new MySqlCommand("SELECT * FROM characters", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Character c = new Character
                    {
                        CharacterId = reader.GetInt32("character_id"),
                        FullName = reader.GetString("full_name"),
                        Nickname = reader.GetString("nickname"),
                        HogwartsHouse = reader.GetString("hogwarts_house"),
                        InterpretedBy = reader.GetString("interpreted_by"),
                        ImageUrl = reader.GetString("image"),
                        Birthdate = reader.IsDBNull(reader.GetOrdinal("birthdate")) ? (DateTime?)null : reader.GetDateTime("birthdate")
                    };

                    characters.Add(c);
                }
            }
            foreach (var c in characters)
            {
                var item = new ListViewItem(c.CharacterId.ToString());

                item.SubItems.Add(c.FullName);
                item.SubItems.Add(c.Nickname);
                item.SubItems.Add(c.HogwartsHouse);
                item.SubItems.Add(c.Birthdate?.ToShortDateString());

                item.Tag = c;

                listView1.Items.Add(item);
            }
        }
        private void Gyerekekbet(Character c)
        {
            listBox1.Items.Clear();

            string connStr = "server=localhost;user=root;password=;database=harrypotter";

            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();

                var cmd = new MySqlCommand("SELECT child_name FROM children WHERE character_id=@id", conn);

                cmd.Parameters.AddWithValue("@id", c.CharacterId);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    listBox1.Items.Add(reader.GetString("child_name"));
                }
            }
        }
        private void Spellsbet(Character c)
        {
            listBox2.Items.Clear();

            string connStr = "server=localhost;user=root;password=;database=harrypotter";

            using (var conn = new MySqlConnection(connStr))
            {
                conn.Open();

                var cmd = new MySqlCommand(@"SELECT s.name FROM spells s JOIN character_spells cs ON s.spell_id = cs.spell_id WHERE cs.character_id = @id", conn);

                cmd.Parameters.AddWithValue("@id", c.CharacterId);

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    listBox2.Items.Add(reader.GetString("name"));
                }
            }
        }
        private void Kepbet(string url)
        {
            try
            {
                using (var wc = new System.Net.WebClient())
                {
                    var bytes = wc.DownloadData(url);
                    using (var ms = new MemoryStream(bytes))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
            }
            catch
            {
                pictureBox1.Image = null;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            BookForm bookForm = new BookForm();
            bookForm.Show();
        }
    }
}
