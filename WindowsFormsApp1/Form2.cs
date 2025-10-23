using BUS;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GUI
{
    public partial class Form2 : Form
    {
        private readonly FacultyService facultyService = new FacultyService();
        private readonly MajorService majorService = new MajorService();
        private readonly StudentService studentService = new StudentService();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                var listFaculties = facultyService.GetAll();
                FillFacultyComboBox(listFaculties);

                cmbMa.DataSource = null;
                dataGridView1.Rows.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void FillFacultyComboBox(List<Faculty> listFaculties)
        {
            cmbFac.DataSource = null;
            cmbFac.DataSource = listFaculties;
            cmbFac.DisplayMember = "FacultyName";
            cmbFac.ValueMember = "FacultyID";
        }

        private void cmbFac_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFac.SelectedItem is Faculty selectedFaculty)
            {
                int selectedFacultyId = selectedFaculty.FacultyID;

                var listMajors = majorService.GetByFaculty(selectedFacultyId);
                cmbMa.DataSource = listMajors;
                cmbMa.DisplayMember = "Name";
                cmbMa.ValueMember = "MajorID";

                var listStudents = studentService.GetByFacultyAndNoMajor(selectedFacultyId);
                BindGrid(listStudents);
            }
        }

        private void BindGrid(List<Student> listStudents)
        {
            dataGridView1.Rows.Clear();
                foreach (var student in listStudents)
            {
                int index = dataGridView1.Rows.Add();
                dataGridView1.Rows[index].Cells["colStudentID"].Value = student.StudentID;
                dataGridView1.Rows[index].Cells["colFullName"].Value = student.FullName;
            }
        }



        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (cmbMa.SelectedItem is Major selectedMajor)
            {
                int majorId = selectedMajor.MajorID;
                List<string> selectedStudentIDs = new List<string>();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    DataGridViewCheckBoxCell chkCell = row.Cells["colCheck"] as DataGridViewCheckBoxCell;

                    if (chkCell != null && chkCell.Value != null && (bool)chkCell.Value == true)
                    {
                        string studentId = row.Cells["colStudentID"].Value.ToString();
                        selectedStudentIDs.Add(studentId);
                    }
                }

                if (selectedStudentIDs.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn ít nhất một sinh viên để đăng ký!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    studentService.AssignMajorToStudents(majorId, selectedStudentIDs);
                    MessageBox.Show($"Đã đăng ký thành công {selectedStudentIDs.Count} sinh viên vào chuyên ngành {selectedMajor.Name}!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    int selectedFacultyId = ((Faculty)cmbFac.SelectedItem).FacultyID;
                    var updatedListStudents = studentService.GetByFacultyAndNoMajor(selectedFacultyId);
                    BindGrid(updatedListStudents);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã xảy ra lỗi trong quá trình đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một chuyên ngành!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}