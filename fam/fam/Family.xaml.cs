using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace fam
{
    public partial class Family : Window
    {
        public Family(String ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
            Loaded += Family_Loaded;
        }

        public String ConnectString;

        private void Family_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFamilyMembers();
        }

        private void LoadFamilyMembers()
        {
            try
            {
                string queryString = @"SELECT * FROM FamilyMembers";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand table = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = table.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dgfam.ItemsSource = dt.DefaultView;
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки членов семьи: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Status.Text))
            {
                MessageBox.Show("Введите статус члена семьи!");
                return;
            }

            if (string.IsNullOrWhiteSpace(name.Text))
            {
                MessageBox.Show("Введите фамилию и имя!");
                return;
            }

            if (date_rozd.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату рождения!");
                return;
            }

            try
            {
                string queryString = @"INSERT INTO FamilyMembers (status, member_name, birthday) 
                                       VALUES (@status, @member_name, @birthday)";

                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand insert = new SqlCommand(queryString, con);
                    insert.Parameters.AddWithValue("@status", Status.Text);
                    insert.Parameters.AddWithValue("@member_name", name.Text);
                    insert.Parameters.AddWithValue("@birthday", date_rozd.SelectedDate.Value);

                    con.Open();
                    insert.ExecuteNonQuery();
                    con.Close();
                }

                LoadFamilyMembers();
                ClearFields();
                MessageBox.Show("Член семьи успешно добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления члена семьи: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ID_fam.Text))
            {
                MessageBox.Show("Выберите члена семьи для редактирования!");
                return;
            }

            if (string.IsNullOrWhiteSpace(Status.Text))
            {
                MessageBox.Show("Введите статус члена семьи!");
                return;
            }

            if (string.IsNullOrWhiteSpace(name.Text))
            {
                MessageBox.Show("Введите фамилию и имя!");
                return;
            }

            if (date_rozd.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату рождения!");
                return;
            }

            try
            {
                string updateQuery = @"UPDATE FamilyMembers 
                                       SET status = @status, 
                                           member_name = @member_name, 
                                           birthday = @birthday 
                                       WHERE member_id = @member_id";

                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand update = new SqlCommand(updateQuery, con);
                    update.Parameters.AddWithValue("@status", Status.Text);
                    update.Parameters.AddWithValue("@member_name", name.Text);
                    update.Parameters.AddWithValue("@birthday", date_rozd.SelectedDate.Value);
                    update.Parameters.AddWithValue("@member_id", ID_fam.Text);

                    con.Open();
                    int rowsAffected = update.ExecuteNonQuery();
                    con.Close();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Данные успешно обновлены!");
                    }
                }

                LoadFamilyMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления данных: " + ex.Message);
            }
        }

        private void btnfamDelete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ID_fam.Text))
            {
                MessageBox.Show("Выберите члена семьи для удаления!");
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этого члена семьи?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    string checkQuery = @"SELECT COUNT(*) FROM Payments WHERE family_member = @member_id";
                    string deleteQuery = @"DELETE FROM FamilyMembers WHERE member_id = @member_id";

                    using (SqlConnection con = new SqlConnection(ConnectString))
                    {
                        con.Open();

                        SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                        checkCmd.Parameters.AddWithValue("@member_id", ID_fam.Text);
                        int paymentCount = (int)checkCmd.ExecuteScalar();

                        if (paymentCount > 0)
                        {
                            if (MessageBox.Show($"У этого члена семьи есть {paymentCount} платеж(ей). Все равно удалить?",
                                "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.No)
                            {
                                con.Close();
                                return;
                            }
                        }


                        SqlCommand delete = new SqlCommand(deleteQuery, con);
                        delete.Parameters.AddWithValue("@member_id", ID_fam.Text);

                        int rowsAffected = delete.ExecuteNonQuery();
                        con.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Член семьи успешно удален!");
                        }
                    }

                    LoadFamilyMembers();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления члена семьи: " + ex.Message);
                }
            }
        }

        private void dataGridFamily_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgfam.SelectedItem != null)
            {
                DataRowView row = (DataRowView)dgfam.SelectedItem;
                ID_fam.Text = row["member_id"].ToString();
                Status.Text = row["status"].ToString();
                name.Text = row["member_name"].ToString();

                // Обработка даты рождения
                if (row["birthday"] != DBNull.Value)
                {
                    DateTime birthday;
                    if (DateTime.TryParse(row["birthday"].ToString(), out birthday))
                    {
                        date_rozd.SelectedDate = birthday;
                    }
                    else
                    {
                        date_rozd.SelectedDate = null;
                    }
                }
                else
                {
                    date_rozd.SelectedDate = null;
                }
            }
        }

        private void ClearFields()
        {
            ID_fam.Clear();
            Status.Clear();
            name.Clear();
            date_rozd.SelectedDate = null;
            dgfam.SelectedItem = null;
        }
    }
}