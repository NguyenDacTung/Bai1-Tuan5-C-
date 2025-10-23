using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using BUS; 
using DAL.Models; 

namespace GUI
{
    public partial class Form1 : Form
    {
        private readonly StudentService studentService = new StudentService();
        private readonly FacultyService facultyService = new FacultyService();

        private string avatarFilePath = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                var listFaculties = facultyService.GetAll();
                FillFacultyComboBox(listFaculties);

                var listStudents = studentService.GetAll();
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
            }
        }

        private void FillFacultyComboBox(List<Faculty> listFaculties)
        {
            this.cmbFaculty.DataSource = null;
            this.cmbFaculty.DataSource = listFaculties;
            this.cmbFaculty.DisplayMember = "FacultyName";
            this.cmbFaculty.ValueMember = "FacultyID";
        }

        private void BindGrid(List<Student> listStudents)
        {
            dgvStudent.Rows.Clear();
            foreach (var item in listStudents)
            {
                int index = dgvStudent.Rows.Add();
                dgvStudent.Rows[index].Cells["colStudentID"].Value = item.StudentID;
                dgvStudent.Rows[index].Cells["colFullName"].Value = item.FullName;
                dgvStudent.Rows[index].Cells["colAverageScore"].Value = item.AverageScore;
                dgvStudent.Rows[index].Cells["colFaculty"].Value = item.Faculty?.FacultyName;
                dgvStudent.Rows[index].Cells["colMajor"].Value = item.Major?.Name ?? "Chưa có";
            }
        }

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvStudent.Rows.Count)
            {
                try
                {
                    string studentId = dgvStudent.Rows[e.RowIndex].Cells[0].Value.ToString();
                    var student = studentService.FindById(studentId);

                    if (student != null)
                    {
                        txtId.Text = student.StudentID;
                        txtName.Text = student.FullName;
                        txtScore.Text = student.AverageScore.ToString();
                        cmbFaculty.SelectedValue = student.FacultyID;

                        LoadAvatar(student.Avatar);

                        avatarFilePath = string.Empty;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi chọn sinh viên: " + ex.Message);
                }
            }
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            try
            {
                string studentId = txtId.Text;
                if (string.IsNullOrWhiteSpace(studentId))
                {
                    MessageBox.Show("Vui lòng nhập Mã số sinh viên!");
                    return;
                }

                if (!double.TryParse(txtScore.Text, out double averageScore))
                {
                    MessageBox.Show("Điểm trung bình không hợp lệ!");
                    return;
                }

                string avatarFileName = SaveAvatar(avatarFilePath, studentId);

                var existingStudent = studentService.FindById(studentId);
                if (existingStudent != null)
                {
                    existingStudent.FullName = txtName.Text;
                    existingStudent.AverageScore = averageScore;
                    existingStudent.FacultyID = (int)cmbFaculty.SelectedValue;
                    if (!string.IsNullOrEmpty(avatarFileName))
                    {
                        existingStudent.Avatar = avatarFileName;
                    }
                    studentService.Update(existingStudent);
                    MessageBox.Show("Cập nhật thông tin thành công!");
                }
                else
                {
                    var newStudent = new Student()
                    {
                        StudentID = studentId,
                        FullName = txtName.Text,
                        AverageScore = averageScore,
                        FacultyID = (int)cmbFaculty.SelectedValue,
                        Avatar = avatarFileName
                    };
                    studentService.Add(newStudent);
                    MessageBox.Show("Thêm mới sinh viên thành công!");
                }

                var listStudents = studentService.GetAll();
                BindGrid(listStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message);
            }
        }


        private void picB_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    avatarFilePath = openFileDialog.FileName;
                    picB.Image = Image.FromFile(avatarFilePath);
                    picB.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }

        private string SaveAvatar(string sourceFilePath, string studentID)
        {
            if (string.IsNullOrEmpty(sourceFilePath) || !File.Exists(sourceFilePath))
            {
                return null; 
            }

            try
            {
                string folderPath = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileExtension = Path.GetExtension(sourceFilePath);
                string targetFileName = $"{studentID}{fileExtension}";
                string targetFilePath = Path.Combine(folderPath, targetFileName);

                File.Copy(sourceFilePath, targetFilePath, true);

                this.avatarFilePath = string.Empty;

                return targetFileName; 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu ảnh: {ex.Message}");
                return null;
            }
        }

        private void LoadAvatar(string avatarFileName)
        {
            if (string.IsNullOrEmpty(avatarFileName))
            {
                picB.Image = null;
                return;
            }

            string imagePath = Path.Combine(Application.StartupPath, "Images", avatarFileName);
            if (File.Exists(imagePath))
            {
                picB.Image = Image.FromFile(imagePath);
                picB.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                picB.Image = null;
            }
        }

        private void ReloadData()
        {
            try
            {
                if (cbFac.Checked)
                {
                    var filteredList = studentService.GetAllHasNoMajor();
                    BindGrid(filteredList);
                }
                else
                {
                    var fullList = studentService.GetAll();
                    BindGrid(fullList);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lại dữ liệu: " + ex.Message);
            }
        }


        private void cbFac_CheckedChanged(object sender, EventArgs e)
        {
            ReloadData();
        
        }

        private void đăngKýChuyênNgànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 registrationForm = new Form2();
            registrationForm.ShowDialog();
            ReloadData();
        }
    }
}