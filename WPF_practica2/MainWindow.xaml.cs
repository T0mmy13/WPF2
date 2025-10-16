using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace WPF_practica2
{
    public partial class MainWindow : Window
    {
        private Doctor currentDoctor;
        private Patient currentPatient;
        private string currentPatientFile;
        private DispatcherTimer statsTimer;

        public MainWindow()
        {
            InitializeComponent();
            InitializeStatsTimer();
            UpdateStatistics();
        }

        private void InitializeStatsTimer()
        {
            statsTimer = new DispatcherTimer();
            statsTimer.Interval = TimeSpan.FromSeconds(5);
            statsTimer.Tick += StatsTimer_Tick;
            statsTimer.Start();
        }

        private void StatsTimer_Tick(object sender, EventArgs e)
        {
            UpdateStatistics();
        }

        public class Doctor
        {
            public string Name { get; set; }
            public string LastName { get; set; }
            public string MiddleName { get; set; }
            public string Specialization { get; set; }
            public string Password { get; set; }
            public string FileId { get; set; }
        }

        public class Patient
        {
            public string Name { get; set; }
            public string LastName { get; set; }
            public string MiddleName { get; set; }
            public string BirthDay { get; set; }
            public string Diagnosis { get; set; }
            public string Recommendations { get; set; }
            public string FileId { get; set; }
        }

        private void btnReg_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(tbName.Text) ||
                    string.IsNullOrEmpty(tbLastName.Text) ||
                    string.IsNullOrEmpty(tbMiddleName.Text) ||
                    string.IsNullOrEmpty(tbSpec.Text) ||
                    string.IsNullOrEmpty(pbPass.Password) ||
                    string.IsNullOrEmpty(pbConfirmPass.Password))
                {
                    MessageBox.Show("Заполните все поля");
                }
                else if (pbPass.Password != pbConfirmPass.Password)
                {
                    MessageBox.Show("Пароли не совпадают");
                }
                else
                {
                    var Doctor = new Doctor
                    {
                        Name = tbName.Text,
                        LastName = tbLastName.Text,
                        MiddleName = tbMiddleName.Text,
                        Specialization = tbSpec.Text,
                        Password = pbPass.Password,
                    };

                    string folderPath = GetFolderPath(true);
                    Directory.CreateDirectory(folderPath);

                    string fileName = GenerateUniqueFileName(true, folderPath);
                    Doctor.FileId = Path.GetFileNameWithoutExtension(fileName);

                    string fullPath = Path.Combine(folderPath, fileName);

                    string json = JsonSerializer.Serialize(Doctor, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(fullPath, json);

                    tbName.Clear();
                    tbLastName.Clear();
                    tbMiddleName.Clear();
                    tbSpec.Clear();
                    pbPass.Clear();
                    pbConfirmPass.Clear();

                    MessageBox.Show($"Доктор зарегистрирован!\nID: {Doctor.FileId}");
                    UpdateStatistics();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}");
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string doctorId = tbLoginId.Text.Trim();
                string password = pbLoginPass.Password;

                if (string.IsNullOrEmpty(doctorId) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Введите ID и пароль");
                    return;
                }

                string doctorsFolder = GetFolderPath(true);
                string doctorFile = Path.Combine(doctorsFolder, $"D_{doctorId}.json");

                if (!File.Exists(doctorFile))
                {
                    MessageBox.Show("Врач с таким ID не найден");
                    return;
                }

                string json = File.ReadAllText(doctorFile);
                Doctor doctor = JsonSerializer.Deserialize<Doctor>(json);

                if (doctor.Password == password)
                {
                    currentDoctor = doctor;
                    UpdateCurrentDoctorDisplay();
                    MessageBox.Show($"Успешный вход! Добро пожаловать, {doctor.LastName} {doctor.Name} {doctor.MiddleName}");

                    tbLoginId.Clear();
                    pbLoginPass.Clear();
                }
                else
                {
                    MessageBox.Show("Неверный пароль");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка входа: {ex.Message}");
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentDoctor == null)
                {
                    MessageBox.Show("Сначала войдите в систему как врач");
                    return;
                }

                string patientId = tbSearchPatient.Text.Trim();

                if (string.IsNullOrEmpty(patientId))
                {
                    MessageBox.Show("Введите ID пациента");
                    return;
                }

                string patientsFolder = GetFolderPath(false);
                string patientFile = Path.Combine(patientsFolder, $"P_{patientId}.json");

                if (!File.Exists(patientFile))
                {
                    MessageBox.Show("Пациент с таким ID не найден");
                    return;
                }

                string json = File.ReadAllText(patientFile);
                currentPatient = JsonSerializer.Deserialize<Patient>(json);
                currentPatientFile = patientFile;
                currentPatient.FileId = patientId;

                UpdateCurrentPatientDisplay();
                UpdateEditPatientFields();

                tbDiagnosis.Text = currentPatient.Diagnosis ?? "";
                tbRecommendations.Text = currentPatient.Recommendations ?? "";

                MessageBox.Show($"Пациент найден: {currentPatient.LastName} {currentPatient.Name} {currentPatient.MiddleName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска пациента: {ex.Message}");
            }
        }

        private void btnSaveAdmission_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentDoctor == null)
                {
                    MessageBox.Show("Сначала войдите в систему как врач");
                    return;
                }

                if (currentPatient == null)
                {
                    MessageBox.Show("Сначала найдите пациента");
                    return;
                }

                currentPatient.Diagnosis = tbDiagnosis.Text;
                currentPatient.Recommendations = tbRecommendations.Text;

                string json = JsonSerializer.Serialize(currentPatient, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(currentPatientFile, json);

                MessageBox.Show("Приём пациента сохранен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения приёма: {ex.Message}");
            }
        }

        private void btnAddPatient_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(tbPatName.Text) ||
                    string.IsNullOrEmpty(tbPatLastName.Text) ||
                    string.IsNullOrEmpty(tbPatMiddleName.Text) ||
                    string.IsNullOrEmpty(tbPatBirthday.Text))
                {
                    MessageBox.Show("Заполните все поля");
                }
                else
                {
                    var Patient = new Patient
                    {
                        Name = tbPatName.Text,
                        LastName = tbPatLastName.Text,
                        MiddleName = tbPatMiddleName.Text,
                        BirthDay = tbPatBirthday.Text
                    };

                    string folderPath = GetFolderPath(false);
                    Directory.CreateDirectory(folderPath);

                    string fileName = GenerateUniqueFileName(false, folderPath);
                    Patient.FileId = Path.GetFileNameWithoutExtension(fileName).Substring(2);

                    string fullPath = Path.Combine(folderPath, fileName);

                    string json = JsonSerializer.Serialize(Patient, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(fullPath, json);

                    tbPatName.Clear();
                    tbPatLastName.Clear();
                    tbPatMiddleName.Clear();
                    tbPatBirthday.Clear();

                    MessageBox.Show($"Пациент добавлен!\nID: {Patient.FileId}");
                    UpdateStatistics();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления пациента: {ex.Message}");
            }
        }

        private void btnSavePatient_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentPatient == null)
                {
                    MessageBox.Show("Сначала найдите пациента для редактирования");
                    return;
                }

                currentPatient.Name = tbEditName.Text;
                currentPatient.LastName = tbEditLastName.Text;
                currentPatient.MiddleName = tbEditMiddleName.Text;
                currentPatient.BirthDay = tbEditBirthday.Text;

                string json = JsonSerializer.Serialize(currentPatient, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(currentPatientFile, json);

                UpdateCurrentPatientDisplay();

                MessageBox.Show("Данные пациента обновлены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения пациента: {ex.Message}");
            }
        }

        private string GenerateUniqueFileName(bool user, string folderPath)
        {
            if (user)
            {
                Random rnd = new Random();
                string fileName;
                string fullPath;

                for (int i = 0; i < 10; i++)
                {
                    int rndNum = rnd.Next(10000, 99999);
                    fileName = $"D_{rndNum}.json";
                    fullPath = Path.Combine(folderPath, fileName);

                    if (!File.Exists(fullPath))
                        return fileName;
                }
                return $"D_{DateTime.Now:yyyyMMddHHmmssfff}.json";
            }
            else
            {
                Random rnd = new Random();
                string fileName;
                string fullPath;

                for (int i = 0; i < 10; i++)
                {
                    int rndNum = rnd.Next(1000000, 9999999);
                    fileName = $"P_{rndNum}.json";
                    fullPath = Path.Combine(folderPath, fileName);

                    if (!File.Exists(fullPath))
                        return fileName;
                }
                return $"P_{DateTime.Now:yyyyMMddHHmmssfff}.json";
            }
        }

        private string GetFolderPath(bool user)
        {
            if (user)
            {
                string RootDir = Directory.GetCurrentDirectory();
                return Path.Combine(RootDir, "Doctors");
            }
            else
            {
                string RootDir = Directory.GetCurrentDirectory();
                return Path.Combine(RootDir, "Patients");
            }
        }

        private void UpdateCurrentDoctorDisplay()
        {
            if (currentDoctor != null)
            {
                string displayText = $"{currentDoctor.LastName} {currentDoctor.Name} {currentDoctor.MiddleName}\n" +
                                   $"Специализация: {currentDoctor.Specialization}\n" +
                                   $"ID: {currentDoctor.FileId}";

                tbCurrentDoctor.Text = displayText;
            }
        }

        private void UpdateCurrentPatientDisplay()
        {
            if (currentPatient != null)
            {
                string displayText = $"{currentPatient.LastName} {currentPatient.Name} {currentPatient.MiddleName}\n" +
                                   $"Дата рождения: {currentPatient.BirthDay}\n" +
                                   $"ID: {currentPatient.FileId}";

                tbCurrentPatient.Text = displayText;
            }
        }

        private void UpdateEditPatientFields()
        {
            if (currentPatient != null)
            {
                tbEditName.Text = currentPatient.Name;
                tbEditLastName.Text = currentPatient.LastName;
                tbEditMiddleName.Text = currentPatient.MiddleName;
                tbEditBirthday.Text = currentPatient.BirthDay;
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                string doctorsFolder = GetFolderPath(true);
                string patientsFolder = GetFolderPath(false);

                int doctorCount = 0;
                int patientCount = 0;

                if (Directory.Exists(doctorsFolder))
                {
                    var doctorFiles = Directory.GetFiles(doctorsFolder, "D_*.json");
                    doctorCount = doctorFiles.Length;
                }

                if (Directory.Exists(patientsFolder))
                {
                    var patientFiles = Directory.GetFiles(patientsFolder, "P_*.json");
                    patientCount = patientFiles.Length;
                }

                lblPatCount.Content = patientCount.ToString();
                lblDocCount.Content = doctorCount.ToString();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обновления статистики: {ex.Message}");
            }
        }

        private void tbName_TextChanged(object sender, TextChangedEventArgs e)
        {
        }

        protected override void OnClosed(EventArgs e)
        {
            statsTimer?.Stop();
            base.OnClosed(e);
        }
    }
}