using exam.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace exam.Data
{
    internal class DataContext
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\user\\source\\repos\\exam\\exam\\DataBases\\Database.mdf;Integrated Security=True";
        SqlConnection connection;
        List<User> users = new List<User>();
        List<Product> products = new List<Product>();
        List<Order> orders = new List<Order>();
        User user;
        Product product;
        public List<User> getUsers()
        {
            return users;
        }

        public List<Product> getProducts()
        {
            return products;
        }

        public List<Order> GetOrders()
        {
            return orders;
        }




        public async Task getObjectFromDB(string objectName)
        {
            if (objectName == "user" && users != null)
            {
                users.Clear();
            }
            else if (objectName == "product" && products != null)
            {
                products.Clear();
            }
            else if(objectName == "order" && orders != null)
            {
                orders.Clear();
            }

            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.OpenAsync();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                if (objectName == "user")
                {
                    sqlCommand.CommandText = "SELECT * FROM Users";
                }
                else if (objectName == "product")
                {
                    sqlCommand.CommandText = "SELECT * FROM Products";
                }
                else if (objectName == "order")
                {
                    sqlCommand.CommandText = "SELECT * FROM Orders";
                }
                else
                {
                    MessageBox.Show("Ошибка");
                    return;
                }
                sqlCommand.Connection = sqlConnection;
                using (SqlDataReader reader = await sqlCommand.ExecuteReaderAsync())
                {
                    if (reader.HasRows)
                    {
                        if (objectName == "user")
                        {
                            while (await reader.ReadAsync())
                            {
                                users.Add(new User(Guid.Parse(reader.GetString(0)), reader.GetString(1), reader.GetString(2), (User.RoleType)Enum.Parse(typeof(User.RoleType), reader.GetString(3))));
                            }
                        }
                        else if (objectName == "product")
                        {
                            while (await reader.ReadAsync())
                            {
                                products.Add(new Product(Guid.Parse(reader.GetString(0)), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetDouble(4)));
                            }
                        }
                        else if (objectName == "order")
                        {

                            while (await reader.ReadAsync())
                            {
                                List<Guid> productsIds = new List<Guid>();
                                foreach (string productId in reader.GetString(2).Split(" "))
                                {
                                    productsIds.Add(Guid.Parse(productId));
                                }
                                orders.Add(new Order(Guid.Parse(reader.GetString(0)), Guid.Parse(reader.GetString(1)), productsIds));
                            }
                        }

                    }
                }
            }
        }
        


        public async Task addUser(User user)
        {
            if (users != null)
            {
                this.getUsers();
                foreach (var oneUser in users)
                {
                    if (oneUser.UserName == user.UserName)
                    {
                        MessageBox.Show($"Пользователь с именем {user.UserName} уже существует.");
                        return;
                    }
                }
            }
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.OpenAsync();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = $"INSERT INTO Users (UserName, UserPassword, UserRole) VALUES ('{user.UserName}', '{user.Password}', '{user.Role.ToString()}')";
                sqlCommand.Connection = sqlConnection;
                sqlCommand.ExecuteNonQueryAsync(); //отправка запроса без чтения обратных данных
                //sqlCommand.ExecuteReaderAsync(); //отправка запроса с последующим чтением результата
            }
        }


        public async Task addProduct(Product product)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.OpenAsync();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = $"INSERT INTO Products (Name, Description, Category, Price) VALUES ('{product.GetName()}', '{product.GetDescription()}', '{product.GetCategory}', {product.GetPrice()})";
                sqlCommand.Connection = sqlConnection;
                sqlCommand.ExecuteNonQueryAsync();
            }
        }


        private async Task searchUser(Guid id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                await sqlConnection.OpenAsync();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = $"SELECT * FROM Users WHERE Id = '{id.ToString()}'";
                sqlCommand.Connection = sqlConnection;
                //sqlCommand.ExecuteNonQueryAsync(); //отправка запроса без чтения обратных данных
                using (SqlDataReader reader = await sqlCommand.ExecuteReaderAsync())
                {
                    if (reader.HasRows) //проверка наличия строчек
                    {
                        while (await reader.ReadAsync()) //чтение результата построчно
                        {
                            user = new User(Guid.Parse(reader.GetString(0)), reader.GetString(2), reader.GetString(3), (User.RoleType)Enum.Parse(typeof(User.RoleType), reader.GetString(4)));
                        }
                    }
                }
            }
        }

        private async Task searchProduct(Guid id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                await sqlConnection.OpenAsync();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = $"SELECT * FROM Users WHERE Id = '{id.ToString()}'";
                sqlCommand.Connection = sqlConnection;
                //sqlCommand.ExecuteNonQueryAsync(); //отправка запроса без чтения обратных данных
                using (SqlDataReader reader = await sqlCommand.ExecuteReaderAsync())
                {
                    if (reader.HasRows) //проверка наличия строчек
                    {
                        while (await reader.ReadAsync()) //чтение результата построчно
                        {
                            product = new Product(Guid.Parse(reader.GetString(1)), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetDouble(5));
                        }
                    }
                }
            }
        }
        public User getUserById(Guid id)
        {
            searchUser(id);
            return user;
        }

        public Product getProductById(Guid id)
        {
            searchProduct(id);
            return product;
        }
    }
}
