using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CourseManagerGUI
{
    public partial class MainForm : Form
    {
        // ================= CONNECTION STRING =================
        private readonly string connStr = @"Server=localhost;Database=app;Integrated Security=True;TrustServerCertificate=True;";

        // UI Components
        private TabControl tabControl;
        private DataGridView dgvStudents, dgvPrograms, dgvInquiries;

        // Inputs
        private TextBox txtStuId, txtStuFirst, txtStuLast, txtStuEmail, txtStuPass;
        private TextBox txtInstId, txtInstFirst, txtInstLast, txtInstEmail;
        private TextBox txtProgId, txtProgTitle, txtProgDesc, txtProgPrice, txtProgInstId, txtProgCatId;
        private TextBox txtEnrId, txtEnrStuId, txtEnrProgId, txtEnrAmount;

        public MainForm()
        {
            InitializeCustomUI();
        }

        // ================= LAYOUT HELPER (THE FIX) =================
        // This function forces strict boundaries so labels NEVER overlap text boxes
        private void AddField(Panel parent, string labelText, Control inputControl, int col, int row, int width = 140)
        {
            int startX = 10 + (col * 280); // 280px gap per column
            int startY = 15 + (row * 35);  // 35px gap per row

            Label lbl = new Label
            {
                Text = labelText,
                Location = new Point(startX, startY + 3),
                AutoSize = false,     // STOPS THE OVERLAP GLITCH
                Width = 90,           // STRICT WIDTH BOUNDARY
                TextAlign = ContentAlignment.TopRight
            };

            inputControl.Location = new Point(startX + 95, startY);
            inputControl.Width = width;

            parent.Controls.Add(lbl);
            parent.Controls.Add(inputControl);
        }

        // ================= UI SETUP =================
        private void InitializeCustomUI()
        {
            this.Text = "Course Management System";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControl = new TabControl { Dock = DockStyle.Fill, Padding = new Point(10, 10) };

            tabControl.TabPages.Add(CreateStudentTab());
            tabControl.TabPages.Add(CreateInstructorTab());
            tabControl.TabPages.Add(CreateProgramTab());
            tabControl.TabPages.Add(CreateEnrollmentTab());
            tabControl.TabPages.Add(CreateInquiriesTab());

            this.Controls.Add(tabControl);
        }

        // --- TAB 1: STUDENTS ---
        private TabPage CreateStudentTab()
        {
            TabPage page = new TabPage("Students");
            Panel inputPanel = new Panel { Dock = DockStyle.Top, Height = 160 };

            txtStuId = new TextBox();
            txtStuFirst = new TextBox();
            txtStuLast = new TextBox();
            txtStuEmail = new TextBox();
            txtStuPass = new TextBox();

            // Using the helper function to build a perfect grid
            AddField(inputPanel, "ID:", txtStuId, 0, 0, 100);
            AddField(inputPanel, "First Name:", txtStuFirst, 0, 1);
            AddField(inputPanel, "Last Name:", txtStuLast, 1, 1);
            AddField(inputPanel, "Email:", txtStuEmail, 0, 2);
            AddField(inputPanel, "Password:", txtStuPass, 1, 2);

            Button btnAdd = new Button { Text = "Add", Location = new Point(10, 125), Width = 90 };
            btnAdd.Click += BtnAddStudent_Click;
            Button btnUpdate = new Button { Text = "Update", Location = new Point(110, 125), Width = 90 };
            btnUpdate.Click += BtnUpdateStudent_Click;
            Button btnDel = new Button { Text = "Delete", Location = new Point(210, 125), Width = 90 };
            btnDel.Click += BtnDeleteStudent_Click;
            Button btnView = new Button { Text = "Refresh Grid", Location = new Point(310, 125), Width = 120 };
            btnView.Click += (s, e) => LoadGrid("SELECT * FROM Student", dgvStudents);

            inputPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDel, btnView });

            dgvStudents = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true };
            page.Controls.Add(dgvStudents);
            page.Controls.Add(inputPanel);
            return page;
        }

        // --- TAB 2: INSTRUCTORS ---
        private TabPage CreateInstructorTab()
        {
            TabPage page = new TabPage("Instructors");
            Panel inputPanel = new Panel { Dock = DockStyle.Top, Height = 130 };

            txtInstId = new TextBox();
            txtInstFirst = new TextBox();
            txtInstLast = new TextBox();
            txtInstEmail = new TextBox();

            AddField(inputPanel, "ID:", txtInstId, 0, 0, 100);
            AddField(inputPanel, "First Name:", txtInstFirst, 0, 1);
            AddField(inputPanel, "Last Name:", txtInstLast, 1, 1);
            AddField(inputPanel, "Email:", txtInstEmail, 0, 2);

            Button btnAdd = new Button { Text = "Add Instructor", Location = new Point(290, 85), Width = 150 };
            btnAdd.Click += BtnAddInstructor_Click;

            inputPanel.Controls.Add(btnAdd);
            page.Controls.Add(inputPanel);
            return page;
        }

        // --- TAB 3: PROGRAMS ---
        private TabPage CreateProgramTab()
        {
            TabPage page = new TabPage("Programs");
            Panel inputPanel = new Panel { Dock = DockStyle.Top, Height = 160 };

            txtProgId = new TextBox();
            txtProgTitle = new TextBox();
            txtProgDesc = new TextBox();
            txtProgPrice = new TextBox();
            txtProgInstId = new TextBox();
            txtProgCatId = new TextBox();

            AddField(inputPanel, "ID:", txtProgId, 0, 0, 80);
            AddField(inputPanel, "Title:", txtProgTitle, 1, 0, 200);
            AddField(inputPanel, "Description:", txtProgDesc, 0, 1, 480); // Extra wide
            AddField(inputPanel, "Price:", txtProgPrice, 0, 2, 80);
            AddField(inputPanel, "Instructor ID:", txtProgInstId, 1, 2, 80);
            AddField(inputPanel, "Category ID:", txtProgCatId, 2, 2, 80);

            Button btnAdd = new Button { Text = "Add Program", Location = new Point(10, 125), Width = 120 };
            btnAdd.Click += BtnAddProgram_Click;
            Button btnView = new Button { Text = "Refresh Grid", Location = new Point(140, 125), Width = 120 };
            btnView.Click += (s, e) => LoadGrid("SELECT * FROM Program", dgvPrograms);

            inputPanel.Controls.AddRange(new Control[] { btnAdd, btnView });

            dgvPrograms = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true };
            page.Controls.Add(dgvPrograms);
            page.Controls.Add(inputPanel);
            return page;
        }

        // --- TAB 4: ENROLLMENT ---
        private TabPage CreateEnrollmentTab()
        {
            TabPage page = new TabPage("Enrollment");
            Panel inputPanel = new Panel { Dock = DockStyle.Top, Height = 130 };

            txtEnrId = new TextBox();
            txtEnrStuId = new TextBox();
            txtEnrProgId = new TextBox();
            txtEnrAmount = new TextBox();

            AddField(inputPanel, "Enroll ID:", txtEnrId, 0, 0, 100);
            AddField(inputPanel, "Student ID:", txtEnrStuId, 0, 1, 100);
            AddField(inputPanel, "Program ID:", txtEnrProgId, 1, 1, 100);
            AddField(inputPanel, "Amount Paid:", txtEnrAmount, 0, 2, 100);

            Button btnEnroll = new Button { Text = "Enroll Student", Location = new Point(290, 85), Width = 150 };
            btnEnroll.Click += BtnEnrollStudent_Click;

            inputPanel.Controls.Add(btnEnroll);
            page.Controls.Add(inputPanel);
            return page;
        }

        // --- TAB 5: INQUIRIES ---
        private TabPage CreateInquiriesTab()
        {
            TabPage page = new TabPage("Inquiries / Reports");
            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 60 };

            ComboBox cbInquiries = new ComboBox { Location = new Point(10, 20), Width = 350, DropDownStyle = ComboBoxStyle.DropDownList };
            cbInquiries.Items.AddRange(new string[] {
                "9. Most Popular Program",
                "10. Programs w/ Zero Signups Last Month",
                "11. Top Instructor Last Month",
                "12. Students w/ No Units Last Month",
                "13. Active Programs By Category",
                "14. Student Credential Counts"
            });
            cbInquiries.SelectedIndex = 0;

            Button btnRun = new Button { Text = "Run Inquiry", Location = new Point(370, 18), Width = 120 };
            btnRun.Click += (s, e) => RunInquiry(cbInquiries.SelectedIndex);

            topPanel.Controls.Add(cbInquiries);
            topPanel.Controls.Add(btnRun);

            dgvInquiries = new DataGridView { Dock = DockStyle.Fill, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            page.Controls.Add(dgvInquiries);
            page.Controls.Add(topPanel);
            return page;
        }

        // ================= DATABASE HELPERS =================
        private void ExecuteNonQuery(string query, Action<SqlCommand> addParameters, string successMessage)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    addParameters?.Invoke(cmd);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(successMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadGrid(string query, DataGridView grid)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= EVENT HANDLERS =================

        private void BtnAddStudent_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Student (Student_ID, First_Name, Last_Name, Email, Password_Hash) VALUES (@id, @f, @l, @e, @p)";
            ExecuteNonQuery(query, cmd => {
                cmd.Parameters.AddWithValue("@id", int.Parse(txtStuId.Text));
                cmd.Parameters.AddWithValue("@f", txtStuFirst.Text);
                cmd.Parameters.AddWithValue("@l", txtStuLast.Text);
                cmd.Parameters.AddWithValue("@e", txtStuEmail.Text);
                cmd.Parameters.AddWithValue("@p", string.IsNullOrWhiteSpace(txtStuPass.Text) ? "default_hash" : txtStuPass.Text);
            }, "Student Added Successfully!");
            LoadGrid("SELECT * FROM Student", dgvStudents);
        }

        private void BtnUpdateStudent_Click(object sender, EventArgs e)
        {
            string query = "UPDATE Student SET First_Name=@f, Last_Name=@l, Email=@e WHERE Student_ID=@id";
            ExecuteNonQuery(query, cmd => {
                cmd.Parameters.AddWithValue("@id", int.Parse(txtStuId.Text));
                cmd.Parameters.AddWithValue("@f", txtStuFirst.Text);
                cmd.Parameters.AddWithValue("@l", txtStuLast.Text);
                cmd.Parameters.AddWithValue("@e", txtStuEmail.Text);
            }, "Student Updated Successfully!");
            LoadGrid("SELECT * FROM Student", dgvStudents);
        }

        private void BtnDeleteStudent_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM Student WHERE Student_ID=@id";
            ExecuteNonQuery(query, cmd => cmd.Parameters.AddWithValue("@id", int.Parse(txtStuId.Text)), "Student Deleted Successfully!");
            LoadGrid("SELECT * FROM Student", dgvStudents);
        }

        private void BtnAddInstructor_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Instructor (Instructor_ID, First_Name, Last_Name, Email) VALUES (@id, @f, @l, @e)";
            ExecuteNonQuery(query, cmd => {
                cmd.Parameters.AddWithValue("@id", int.Parse(txtInstId.Text));
         
                cmd.Parameters.AddWithValue("@f", txtInstFirst.Text);
                cmd.Parameters.AddWithValue("@l", txtInstLast.Text);
                cmd.Parameters.AddWithValue("@e", txtInstEmail.Text);
            }, "Instructor Added Successfully!");
        }

        private void BtnAddProgram_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Program (Program_ID, Title, Description, Price, Instructor_ID, Category_ID) VALUES (@id, @t, @d, @p, @i, @c)";
            ExecuteNonQuery(query, cmd => {
                cmd.Parameters.AddWithValue("@id", int.Parse(txtProgId.Text));
                cmd.Parameters.AddWithValue("@t", txtProgTitle.Text);
                cmd.Parameters.AddWithValue("@d", txtProgDesc.Text);
                cmd.Parameters.AddWithValue("@p", decimal.Parse(txtProgPrice.Text));
                cmd.Parameters.AddWithValue("@i", int.Parse(txtProgInstId.Text));
                cmd.Parameters.AddWithValue("@c", int.Parse(txtProgCatId.Text));
            }, "Program Added Successfully!");
            LoadGrid("SELECT * FROM Program", dgvPrograms);
        }

        private void BtnEnrollStudent_Click(object sender, EventArgs e)
        {
            string query = "INSERT INTO Enrollment (Enrollment_ID, Student_ID, Program_ID, Status, Amount_Paid) VALUES (@id, @s, @p, 'Active', @a)";
            ExecuteNonQuery(query, cmd => {
                cmd.Parameters.AddWithValue("@id", int.Parse(txtEnrId.Text));
                cmd.Parameters.AddWithValue("@s", int.Parse(txtEnrStuId.Text));
                cmd.Parameters.AddWithValue("@p", int.Parse(txtEnrProgId.Text));
                cmd.Parameters.AddWithValue("@a", decimal.Parse(txtEnrAmount.Text));
            }, "Student Enrolled Successfully!");
        }

        // ================= INQUIRIES ROUTER =================
        private void RunInquiry(int index)
        {
            string query = "";
            switch (index)
            {
                case 0:
                    query = @"SELECT TOP 1 p.Title, COUNT(e.Enrollment_ID) as Signups 
                              FROM Program p JOIN Enrollment e ON p.Program_ID = e.Program_ID 
                              GROUP BY p.Title ORDER BY Signups DESC";
                    break;
                case 1:
                    query = @"SELECT p.Title as 'Zero Signup Programs' FROM Program p 
                              WHERE p.Program_ID NOT IN (
                              SELECT Program_ID FROM Enrollment WHERE DATEDIFF(month, Enrollment_Date, GETDATE()) = 1)";
                    break;
                case 2:
                    query = @"SELECT TOP 1 i.First_Name, i.Last_Name, COUNT(e.Enrollment_ID) as Signups 
                              FROM Instructor i JOIN Program p ON i.Instructor_ID = p.Instructor_ID 
                              JOIN Enrollment e ON p.Program_ID = e.Program_ID 
                              WHERE DATEDIFF(month, e.Enrollment_Date, GETDATE()) = 1 
                              GROUP BY i.First_Name, i.Last_Name ORDER BY Signups DESC";
                    break;
                case 3:
                    query = @"SELECT DISTINCT s.First_Name, s.Last_Name FROM Student s 
                              JOIN Enrollment e ON s.Student_ID = e.Student_ID 
                              WHERE DATEDIFF(month, e.Enrollment_Date, GETDATE()) = 1 AND s.Student_ID NOT IN (
                              SELECT Student_ID FROM UnitProgress WHERE Completion_Status = 'Completed' 
                              AND DATEDIFF(month, Completion_Date, GETDATE()) = 1)";
                    break;
                case 4:
                    query = @"SELECT c.Category_Name, p.Title FROM Category c 
                              JOIN Program p ON c.Category_ID = p.Category_ID 
                              WHERE p.Is_Published = 1 AND DATEDIFF(month, p.Created_At, GETDATE()) <= 1 
                              ORDER BY c.Category_Name";
                    break;
                case 5:
                    query = @"SELECT s.Email, COUNT(c.Credential_ID) as CredentialsEarned FROM Student s 
                              LEFT JOIN Enrollment e ON s.Student_ID = e.Student_ID 
                              LEFT JOIN Credential c ON e.Enrollment_ID = c.Enrollment_ID 
                              GROUP BY s.Email";
                    break;
            }

            if (!string.IsNullOrEmpty(query)) LoadGrid(query, dgvInquiries);
        }
    }
}