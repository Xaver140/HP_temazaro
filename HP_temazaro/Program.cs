using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace HP_temazaro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Spell> spells = new List<Spell>();
            using (StreamReader sr = new StreamReader("HP_spells_sanitized.csv"))
            {
                string line;
                bool first = true;

                while ((line = sr.ReadLine()) != null)
                {
                    if (first) { first = false; continue; }

                    var parts = SplitCsv(line);

                    spells.Add(new Spell
                    {
                        Name = parts[0],
                        Use = parts[1],
                        Index = int.Parse(parts[2])
                    });
                }
            }
            List<Character> characters = new List<Character>();
            using (StreamReader sr = new StreamReader("HP_characters.csv"))
            {
                string line;
                bool first = true;

                while ((line = sr.ReadLine()) != null)
                {
                    if (first) { first = false; continue; }

                    var parts = SplitCsv(line);

                    try
                    {
                        Character c = new Character
                        {
                            FullName = parts[0],
                            Nickname = parts[1],
                            HogwartsHouse = parts[2],
                            InterpretedBy = parts[3],
                            Image = parts[5],
                            Birthdate = DateTime.Parse(parts[6], CultureInfo.InvariantCulture),
                            Index = int.Parse(parts[7])
                        };

                        foreach (var child in parts[4].Split(new[] { ';' }))
                        {
                            c.Children.Add(new Child { FullName = child.Trim() });
                        }

                        foreach (var s in parts[8].Split(new[] { ';' }))
                        {
                            var spell = spells.FirstOrDefault(sp =>
                                sp.Name.Equals(s.Trim(), StringComparison.OrdinalIgnoreCase)
                                || sp.Index.ToString() == s.Trim());

                            if (spell != null)
                                c.KnownSpells.Add(spell);
                            else
                                Console.WriteLine($"Nincs ilyen spell: {s}");
                        }

                        characters.Add(c);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Hiba a sorban: {line}");
                        Console.WriteLine(ex.Message);
                    }
                }
            }
            //-----------------------------------------------------------------------------------------------------------------------------
            foreach (var c in characters.OrderByDescending(c => c.Birthdate))
            {
                Console.WriteLine($"{c.FullName} ({c.Birthdate.ToShortDateString()})");
                Console.WriteLine("Varázslatok: " + string.Join(" , ", c.KnownSpells.Select(s => s.Name)));
                Console.WriteLine("Gyermekek: " + string.Join(" , ", c.Children.Select(ch => ch.FullName)));
                Console.WriteLine();
            }


            //Adatbázisba írás
            string Connstr = "server=localhost;user=root;password=;database=harrypotter";
            using (MySqlConnection conn = new MySqlConnection(Connstr))
            {
                conn.Open();
                foreach (var s in spells)
                {
                    var cmd = new MySqlCommand("INSERT INTO spells (spell_id, name, use_desc) VALUES (@id,@name,@use)", conn);
                    cmd.Parameters.AddWithValue("@id", s.Index);
                    cmd.Parameters.AddWithValue("@name", s.Name);
                    cmd.Parameters.AddWithValue("@use", s.Use);
                    cmd.ExecuteNonQuery();
                }
                foreach (var c in characters)
                {
                    var cmd = new MySqlCommand("INSERT INTO characters (character_id, full_name, nickname, hogwarts_house, interpreted_by, image, birthdate) VALUES (@id,@fn,@nick,@house,@actor,@img,@bd)", conn);
                    cmd.Parameters.AddWithValue("@id", c.Index);
                    cmd.Parameters.AddWithValue("@fn", c.FullName);
                    cmd.Parameters.AddWithValue("@nick", c.Nickname);
                    cmd.Parameters.AddWithValue("@house", c.HogwartsHouse);
                    cmd.Parameters.AddWithValue("@actor", c.InterpretedBy);
                    cmd.Parameters.AddWithValue("@img", c.Image);
                    cmd.Parameters.AddWithValue("@bd", c.Birthdate);
                    cmd.ExecuteNonQuery();
                    foreach (var ch in c.Children)
                    {
                        var cmdChild = new MySqlCommand("INSERT INTO children (character_id, child_name) VALUES (@cid,@name)", conn);
                        cmdChild.Parameters.AddWithValue("@cid", c.Index);
                        cmdChild.Parameters.AddWithValue("@name", ch.FullName);
                        cmdChild.ExecuteNonQuery();
                    }
                    foreach (var sp in c.KnownSpells)
                    {
                        var cmdSp = new MySqlCommand("INSERT INTO character_spells (character_id, spell_id) VALUES (@cid,@sid)", conn);
                        cmdSp.Parameters.AddWithValue("@cid", c.Index);
                        cmdSp.Parameters.AddWithValue("@sid", sp.Index);
                        cmdSp.ExecuteNonQuery();
                    }
                }
                Console.WriteLine("Adatok sikeresen mentve az adatbázisba!");
            }
        }
        static List<string> SplitCsv(string line)
        {

            //extra karakterek
            var matches = Regex.Matches(line, @"(?<=^|,)(\""[^\""]*\""|[^,]*)");

            return matches
                .Cast<Match>()
                .Select(m => m.Value.Trim().Trim('"'))
                .ToList();
        }
    }
}
