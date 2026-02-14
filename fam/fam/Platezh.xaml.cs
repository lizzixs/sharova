using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace fam
{
    public partial class Platezh : Window
    {
        public Platezh(String ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
            Loaded += Platezh_Loaded;
        }

        public String ConnectString;

        private void Platezh_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPayments();
            LoadFamilyMembers();
            LoadGoods();
        }

        private void LoadPayments()
        {
            try
            {
                string queryString = @"SELECT p.*, 
                                              f.member_name as family_member_name,
                                              g.good_name as good_name
                                       FROM Payments p
                                       LEFT JOIN FamilyMembers f ON p.family_member = f.member_id
                                       LEFT JOIN Goods g ON p.good = g.good_id";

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
                MessageBox.Show("Ошибка загрузки платежей: " + ex.Message);
            }
        }

        private void LoadFamilyMembers()
        {
            try
            {
                string queryString = @"SELECT member_id, member_name FROM FamilyMembers";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand cmd = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    memb.Items.Clear();
                    while (reader.Read())
                    {
                        ComboBoxItem item = new ComboBoxItem();
                        item.Content = reader["member_name"].ToString();
                        item.Tag = reader["member_id"].ToString();
                        memb.Items.Add(item);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки членов семьи: " + ex.Message);
            }
        }

        private void LoadGoods()
        {
            try
            {
                string queryString = @"SELECT good_id, good_name FROM Goods";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand cmd = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    name.Items.Clear();
                    while (reader.Read())
                    {
                        ComboBoxItem item = new ComboBoxItem();
                        item.Content = reader["good_name"].ToString();
                        item.Tag = reader["good_id"].ToString();
                        name.Items.Add(item);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (memb.SelectedItem == null)
            {
                MessageBox.Show("Выберите члена семьи!");
                return;
            }

            if (name.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            if (string.IsNullOrWhiteSpace(kolich.Text) || !decimal.TryParse(kolich.Text, out decimal amount))
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            if (string.IsNullOrWhiteSpace(price.Text) || !decimal.TryParse(price.Text, out decimal unitPrice))
            {
                MessageBox.Show("Введите корректную стоимость!");
                return;
            }

            if (date.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату!");
                return;
            }

            try
            {
                string familyMemberId = ((ComboBoxItem)memb.SelectedItem).Tag.ToString();
                string goodId = ((ComboBoxItem)name.SelectedItem).Tag.ToString();

                string queryString = @"INSERT INTO Payments (family_member, good, amount, unit_price, date) 
                                       VALUES (@family_member, @good, @amount, @unit_price, @date)";

                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand insert = new SqlCommand(queryString, con);
                    insert.Parameters.AddWithValue("@family_member", familyMemberId);
                    insert.Parameters.AddWithValue("@good", goodId);
                    insert.Parameters.AddWithValue("@amount", amount);
                    insert.Parameters.AddWithValue("@unit_price", unitPrice);
                    insert.Parameters.AddWithValue("@date", date.SelectedDate.Value);

                    con.Open();
                    insert.ExecuteNonQuery();
                    con.Close();
                }

                LoadPayments();
                ClearFields();
                MessageBox.Show("Платеж успешно добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления платежа: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ID_plat.Text))
            {
                MessageBox.Show("Выберите платеж для редактирования!");
                return;
            }

            if (memb.SelectedItem == null)
            {
                MessageBox.Show("Выберите члена семьи!");
                return;
            }

            if (name.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            if (string.IsNullOrWhiteSpace(kolich.Text) || !decimal.TryParse(kolich.Text, out decimal amount))
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            if (string.IsNullOrWhiteSpace(price.Text) || !decimal.TryParse(price.Text, out decimal unitPrice))
            {
                MessageBox.Show("Введите корректную стоимость!");
                return;
            }

            if (date.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату!");
                return;
            }

            try
            {
                string familyMemberId = ((ComboBoxItem)memb.SelectedItem).Tag.ToString();
                string goodId = ((ComboBoxItem)name.SelectedItem).Tag.ToString();

                string updateQuery = @"UPDATE Payments 
                                       SET family_member = @family_member, 
                                           good = @good, 
                                           amount = @amount, 
                                           unit_price = @unit_price, 
                                           date = @date 
                                       WHERE payment_id = @payment_id";

                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand update = new SqlCommand(updateQuery, con);
                    update.Parameters.AddWithValue("@family_member", familyMemberId);
                    update.Parameters.AddWithValue("@good", goodId);
                    update.Parameters.AddWithValue("@amount", amount);
                    update.Parameters.AddWithValue("@unit_price", unitPrice);
                    update.Parameters.AddWithValue("@date", date.SelectedDate.Value);
                    update.Parameters.AddWithValue("@payment_id", ID_plat.Text);

                    con.Open();
                    int rowsAffected = update.ExecuteNonQuery();
                    con.Close();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Платеж успешно обновлен!");
                    }
                }

                LoadPayments();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления платежа: " + ex.Message);
            }
        }

        private void btnfamDelete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ID_plat.Text))
            {
                MessageBox.Show("Выберите платеж для удаления!");
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этот платеж?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    string deleteQuery = @"DELETE FROM Payments WHERE payment_id = @payment_id";

                    using (SqlConnection con = new SqlConnection(ConnectString))
                    {
                        SqlCommand delete = new SqlCommand(deleteQuery, con);
                        delete.Parameters.AddWithValue("@payment_id", ID_plat.Text);

                        con.Open();
                        int rowsAffected = delete.ExecuteNonQuery();
                        con.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Платеж успешно удален!");
                        }
                    }

                    LoadPayments();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления платежа: " + ex.Message);
                }
            }
        }

        private void dataGridPlatez_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgfam.SelectedItem != null)
            {
                DataRowView row = (DataRowView)dgfam.SelectedItem;
                ID_plat.Text = row["payment_id"].ToString();
                kolich.Text = row["amount"].ToString();
                price.Text = row["unit_price"].ToString();

                if (row["date"] != DBNull.Value)
                {
                    DateTime paymentDate;
                    if (DateTime.TryParse(row["date"].ToString(), out paymentDate))
                    {
                        date.SelectedDate = paymentDate;
                    }
                    else
                    {
                        date.SelectedDate = null;
                    }
                }
                else
                {
                    date.SelectedDate = null;
                }

                string familyMemberId = row["family_member"].ToString();
                foreach (ComboBoxItem item in memb.Items)
                {
                    if (item.Tag.ToString() == familyMemberId)
                    {
                        memb.SelectedItem = item;
                        break;
                    }
                }

                string goodId = row["good"].ToString();
                foreach (ComboBoxItem item in name.Items)
                {
                    if (item.Tag.ToString() == goodId)
                    {
                        name.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void ClearFields()
        {
            ID_plat.Clear();
            memb.SelectedIndex = -1;
            name.SelectedIndex = -1;
            kolich.Clear();
            price.Clear();
            date.SelectedDate = null;
            dgfam.SelectedItem = null;
        }
    }
}