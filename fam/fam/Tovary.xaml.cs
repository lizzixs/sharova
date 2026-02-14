using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace fam
{
    public partial class Tovary : Window
    {
        public Tovary(String ConnectString)
        {
            InitializeComponent();
            this.ConnectString = ConnectString;
            Loaded += Tovary_Loaded;
        }

        public String ConnectString;

        private void Tovary_Loaded(object sender, RoutedEventArgs e)
        {
            LoadGoods();
            LoadGoodTypes(); 
        }

        private void LoadGoods()
        {
            try
            {
                string queryString = @"SELECT * FROM Goods";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand table = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = table.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dgtovara.ItemsSource = dt.DefaultView;
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        private void LoadGoodTypes()
        {
            try
            {
                string queryString = @"SELECT good_type_id, good_type_name FROM GoodTypes";
                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand cmd = new SqlCommand(queryString, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    Kategory.Items.Clear();
                    while (reader.Read())
                    {
                        ComboBoxItem item = new ComboBoxItem();
                        item.Content = reader["good_type_name"].ToString();
                        item.Tag = reader["good_type_id"].ToString();
                        Kategory.Items.Add(item);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки типов товаров: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(name_tov.Text))
            {
                MessageBox.Show("Введите название товара!");
                return;
            }

            if (Kategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }

            try
            {
                string goodTypeId = ((ComboBoxItem)Kategory.SelectedItem).Tag.ToString();
                string queryString = @"INSERT INTO Goods (good_name, type) VALUES (@good_name, @type)";

                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand insert = new SqlCommand(queryString, con);
                    insert.Parameters.AddWithValue("@good_name", name_tov.Text);
                    insert.Parameters.AddWithValue("@type", goodTypeId);

                    con.Open();
                    insert.ExecuteNonQuery();
                    con.Close();
                }

                LoadGoods();
                name_tov.Clear();
                Kategory.SelectedIndex = -1;
                MessageBox.Show("Товар успешно добавлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления товара: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ID.Text))
            {
                MessageBox.Show("Выберите товар для редактирования!");
                return;
            }

            if (string.IsNullOrWhiteSpace(name_tov.Text))
            {
                MessageBox.Show("Введите название товара!");
                return;
            }

            if (Kategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию!");
                return;
            }

            try
            {
                string goodTypeId = ((ComboBoxItem)Kategory.SelectedItem).Tag.ToString();
                string updateQuery = @"UPDATE Goods SET good_name = @good_name, type = @type WHERE good_id = @good_id";

                using (SqlConnection con = new SqlConnection(ConnectString))
                {
                    SqlCommand update = new SqlCommand(updateQuery, con);
                    update.Parameters.AddWithValue("@good_name", name_tov.Text);
                    update.Parameters.AddWithValue("@type", goodTypeId);
                    update.Parameters.AddWithValue("@good_id", ID.Text);

                    con.Open();
                    int rowsAffected = update.ExecuteNonQuery();
                    con.Close();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Товар успешно обновлен!");
                    }
                }

                LoadGoods();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления товара: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ID.Text))
            {
                MessageBox.Show("Выберите товар для удаления!");
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этот товар?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    string deleteQuery = @"DELETE FROM Goods WHERE good_id = @good_id";

                    using (SqlConnection con = new SqlConnection(ConnectString))
                    {
                        SqlCommand delete = new SqlCommand(deleteQuery, con);
                        delete.Parameters.AddWithValue("@good_id", ID.Text);

                        con.Open();
                        int rowsAffected = delete.ExecuteNonQuery();
                        con.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Товар успешно удален!");
                        }
                    }

                    LoadGoods();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления товара: " + ex.Message);
                }
            }
        }

        private void dataGridTovary_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgtovara.SelectedItem != null)
            {
                DataRowView row = (DataRowView)dgtovara.SelectedItem;
                ID.Text = row["good_id"].ToString();
                name_tov.Text = row["good_name"].ToString();

                string goodTypeId = row["type"].ToString();
                foreach (ComboBoxItem item in Kategory.Items)
                {
                    if (item.Tag.ToString() == goodTypeId)
                    {
                        Kategory.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void ClearFields()
        {
            ID.Clear();
            name_tov.Clear();
            Kategory.SelectedIndex = -1;
            dgtovara.SelectedItem = null;
        }
    }
}