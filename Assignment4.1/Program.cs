/*
Design a personal phone /address book using Dictionary collection. Write a person class to store details of person like : FirstName , LastName , Mobile Phone , Work Phone and Address.
Provide a grid to display all, add more, delete ( with confirmation message) and search by name.

Search should show details of person searched. You may use the key as name of person.
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

public class Person
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MobilePhone { get; set; } = string.Empty;
    public string WorkPhone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class PhoneBookForm : Form
{
    Dictionary<string, Person> phoneBook =
        new Dictionary<string, Person>(
            StringComparer.OrdinalIgnoreCase);

    TextBox txtFirstName = new TextBox();
    TextBox txtLastName = new TextBox();
    TextBox txtMobilePhone = new TextBox();
    TextBox txtWorkPhone = new TextBox();
    TextBox txtAddress = new TextBox();
    TextBox txtSearch = new TextBox();

    DataGridView dgvPhoneBook = new DataGridView();

    public PhoneBookForm()
    {
        Text = "Personal Phone Book";
        Size = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;

        // Create labels and textboxes
        AddField("First Name:", txtFirstName, 20);
        AddField("Last Name:", txtLastName, 55);
        AddField("Mobile Phone:", txtMobilePhone, 90);
        AddField("Work Phone:", txtWorkPhone, 125);
        AddField("Address:", txtAddress, 160);
        AddField("Search Name:", txtSearch, 250);

        // Add button
        Button btnAdd = new Button();
        btnAdd.Text = "Add Person";
        btnAdd.Location = new Point(20, 205);
        btnAdd.Size = new Size(120, 30);
        btnAdd.Click += AddPerson;

        // Delete button
        Button btnDelete = new Button();
        btnDelete.Text = "Delete Person";
        btnDelete.Location = new Point(150, 205);
        btnDelete.Size = new Size(120, 30);
        btnDelete.Click += DeletePerson;

        // Display all button
        Button btnDisplayAll = new Button();
        btnDisplayAll.Text = "Display All";
        btnDisplayAll.Location = new Point(280, 205);
        btnDisplayAll.Size = new Size(120, 30);
        btnDisplayAll.Click += (sender, e) => DisplayAll();

        // Search button
        Button btnSearch = new Button();
        btnSearch.Text = "Search";
        btnSearch.Location = new Point(420, 250);
        btnSearch.Size = new Size(100, 25);
        btnSearch.Click += SearchPerson;

        // Configure DataGridView
        dgvPhoneBook.Location = new Point(20, 295);
        dgvPhoneBook.Size = new Size(840, 240);
        dgvPhoneBook.ReadOnly = true;
        dgvPhoneBook.AutoGenerateColumns = true;
        dgvPhoneBook.AllowUserToAddRows = false;
        dgvPhoneBook.AllowUserToDeleteRows = false;
        dgvPhoneBook.MultiSelect = false;

        dgvPhoneBook.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

        dgvPhoneBook.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        // Add controls to the form
        Controls.Add(btnAdd);
        Controls.Add(btnDelete);
        Controls.Add(btnDisplayAll);
        Controls.Add(btnSearch);
        Controls.Add(dgvPhoneBook);

        DisplayAll();
    }

    // Create a label and its corresponding textbox
    private void AddField(string labelText,
                          TextBox textBox, int y)
    {
        Label label = new Label();

        label.Text = labelText;
        label.Location = new Point(20, y);
        label.Size = new Size(120, 25);

        textBox.Location = new Point(150, y);
        textBox.Size = new Size(250, 25);

        Controls.Add(label);
        Controls.Add(textBox);
    }

    // Display all people in the grid
    private void DisplayAll()
    {
        dgvPhoneBook.DataSource = null;
        dgvPhoneBook.DataSource =
            phoneBook.Values.ToList();
    }

    // Add a new person
    private void AddPerson(object? sender, EventArgs e)
    {
        string firstName = txtFirstName.Text.Trim();
        string lastName = txtLastName.Text.Trim();

        string fullName = firstName + " " + lastName;

        if (firstName == "" || lastName == "")
        {
            MessageBox.Show(
                "Please enter a first and last name.");

            return;
        }

        if (phoneBook.ContainsKey(fullName))
        {
            MessageBox.Show("Person already exists.");
            return;
        }

        Person person = new Person
        {
            FirstName = firstName,
            LastName = lastName,
            MobilePhone = txtMobilePhone.Text.Trim(),
            WorkPhone = txtWorkPhone.Text.Trim(),
            Address = txtAddress.Text.Trim()
        };

        phoneBook.Add(fullName, person);

        DisplayAll();
        ClearFields();

        MessageBox.Show("Person added successfully.");
    }

    // Delete a selected person
    private void DeletePerson(object? sender, EventArgs e)
    {
        if (dgvPhoneBook.CurrentRow == null)
        {
            MessageBox.Show(
                "Please select a person to delete.");

            return;
        }

        Person? person =
            dgvPhoneBook.CurrentRow.DataBoundItem as Person;

        if (person == null)
        {
            return;
        }

        string fullName =
            person.FirstName + " " + person.LastName;

        DialogResult result = MessageBox.Show(
            "Are you sure you want to delete "
            + fullName + "?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            phoneBook.Remove(fullName);

            DisplayAll();

            MessageBox.Show(
                "Person deleted successfully.");
        }
    }

    // Search for a person by full name
    private void SearchPerson(object? sender, EventArgs e)
    {
        string name = txtSearch.Text.Trim();

        if (name == "")
        {
            MessageBox.Show("Please enter a name.");
            return;
        }

        if (phoneBook.ContainsKey(name))
        {
            Person person = phoneBook[name];

            dgvPhoneBook.DataSource = null;

            dgvPhoneBook.DataSource = new List<Person>
            {
                person
            };
        }
        else
        {
            MessageBox.Show("Person not found.");
        }
    }

    // Clear input fields after adding a person
    private void ClearFields()
    {
        txtFirstName.Clear();
        txtLastName.Clear();
        txtMobilePhone.Clear();
        txtWorkPhone.Clear();
        txtAddress.Clear();
    }
}

public class Program
{
    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();

        Application.SetCompatibleTextRenderingDefault(
            false);

        Application.Run(new PhoneBookForm());
    }
}
