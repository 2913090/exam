using exam.Data;
using exam.Models;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace exam
{
    public partial class AuthorizationForm : Form
    {
        string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\user\\source\\repos\\exam\\exam\\DataBases\\Database.mdf;Integrated Security=True";
        DataContext dataContext = new DataContext();
        string userState = "guest";
        public AuthorizationForm()
        {
            InitializeComponent();
            //tabControl.Appearance = TabAppearance.FlatButtons;
            //tabControl.ItemSize = new Size(0, 1);
            //tabControl.SizeMode = TabSizeMode.Fixed;
        }

        private async void loginButton_Click(object sender, EventArgs e)
        {
            goToPage(userNameTextBox.Text, passwordTextBox.Text, false);
        }

        private void WithoutAccountButton_Click(object sender, EventArgs e)
        {
            loginTabControl.SelectedIndex = 1;
        }

        private async void signInButton_Click(object sender, EventArgs e)
        {
            goToPage(userNameTextBox.Text, passwordTextBox.Text, true);
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loginTabControl.SelectedIndex == 1)
            {
                switch (userState)
                {
                    case "guest":
                        accountsTabControl.TabPages.Remove(adminPage);
                        accountsTabControl.TabPages.Remove(adminPage);
                        
                        break;
                    case "user":

                        break;
                    case "manager":

                        break;
                    case "admin":
                        accountsTabControl.SelectedIndex = 1;
                        break;
                }
            }
            else if (loginTabControl.SelectedIndex == 0)
            {
                userNameTextBox.Text = "";
                passwordTextBox.Text = "";

            }
        }





        private async void goToPage(string userName, string password, bool isSignIn)
        {
            try
            {
                if (userName != "")
                {
                    if (password != "")
                    {

                        await dataContext.getObjectFromDB("user");
                        List<Models.User> users = dataContext.getUsers();
                        bool flag = false;
                        if (isSignIn)
                        {
                            foreach (Models.User user in users)
                            {
                                if (user.UserName == userName && user.Password == password)
                                {
                                    if (user.Role.ToString() == "user" || user.Role.ToString() == "manager" || user.Role.ToString() == "admin")
                                    {
                                        userState = user.Role.ToString();
                                        loginTabControl.SelectedIndex = 1;
                                        flag = true;
                                    }
                                    else MessageBox.Show("Ошибка");
                                }
                                if (flag) break;
                            }
                            if (!flag) MessageBox.Show("Неверное имя пользователя или пароль");
                        }
                        else
                        {
                            foreach (Models.User user in users)
                            {
                                if (user.UserName == userName)
                                {
                                    MessageBox.Show($"Пользователь с именем '{userName}' уже существует");
                                    flag = true;
                                }
                                if (flag) break;
                            }
                            if (!flag)
                            {
                                userState = "user";
                                await dataContext.addUser(new Models.User(Guid.NewGuid(), userName, password, Models.User.RoleType.user));
                                loginTabControl.SelectedIndex = 1;
                            }
                        }
                    }
                    else MessageBox.Show("Поле \"Пароль\" не заполнено");
                }
                else MessageBox.Show("Поле \"Имя пользователя\" не заполнено");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка");
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            loginTabControl.SelectedIndex = 0;
        }
    }
}
