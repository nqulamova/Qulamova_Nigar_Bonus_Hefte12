
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace StudentImporter
{
    public partial class Form1 : Form
    {
        private List<string> _emails = new List<string>();

        public Form1()
        {
            InitializeComponent();

            button1.Click += button1_Click;
        }

        private Student Validate(StudentDto dto)
        {
            if (dto == null)
                throw new ArgumentException("Student data is empty.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("Email is empty.");

            int age;

            if (!int.TryParse(dto.Age, out age))
                throw new InvalidAgeException("Age is not a number: " + dto.Age);

            if (age < 16 || age > 60)
                throw new InvalidAgeException("Age must be between 16 and 60: " + age);

            string email = dto.Email.Trim();

            if (_emails.Contains(email))
                throw new DuplicateEmailException(email);

            _emails.Add(email);

            return new Student
            {
                Name = dto.Name,
                Age = age,
                Email = email
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "Loading...";
            listBox1.Items.Clear();
            dataGridView1.DataSource = null;
            _emails.Clear();

            List<Student> students = new List<Student>();

            try
            {
                string json = File.ReadAllText("students.json");

                List<StudentDto> items =
                    JsonConvert.DeserializeObject<List<StudentDto>>(json);

                if (items == null)
                    throw new JsonSerializationException("JSON list is empty.");

                for (int i = 0; i < items.Count; i++)
                {
                    try
                    {
                        students.Add(Validate(items[i]));
                    }
                    catch (InvalidAgeException ex)
                    {
                        listBox1.Items.Add(
                            "Element " + (i + 1) + ": " + ex.Message);
                    }
                    catch (DuplicateEmailException ex)
                    {
                        listBox1.Items.Add(
                            "Element " + (i + 1) + ": " + ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        listBox1.Items.Add(
                            "Element " + (i + 1) + ": " + ex.Message);
                    }
                }

                dataGridView1.DataSource = students;

                label1.Text = "Ready: " + students.Count +
                    " valid, " + listBox1.Items.Count + " invalid students.";
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(
                    "students.json file was not found.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                label1.Text = "Error";
            }
            catch (JsonException ex)
            {
                MessageBox.Show(
                    "JSON file is invalid: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                label1.Text = "Error";
            }
            finally
            {
                label1.Text += " (Operation finished)";
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
