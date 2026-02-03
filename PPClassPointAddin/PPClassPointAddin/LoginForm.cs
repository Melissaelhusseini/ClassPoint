using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace PPClassPointAddin
{
    public partial class LoginForm : Form
    {
        // HttpClient for API requests
        private static readonly HttpClient client = new HttpClient();

        // Public properties to store signed-in user info
        public string UserFullName { get; private set; }
        public string UserEmail { get; private set; }

        public int UserId { get; private set; }


        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "";
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Signing in...";

            var data = new
            {
                email = txtEmail.Text.Trim(),
                password = txtPassword.Text.Trim()
            };

            try
            {
                // Serialize the login data
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Send POST request to backend
                var response = await client.PostAsync("http://127.0.0.1:5000/signin", content);
                var result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // Deserialize JSON response
                    dynamic res = JsonConvert.DeserializeObject(result);

                    // Store user info for Ribbon access
                    this.UserFullName = res.fullname;
                    this.UserEmail = txtEmail.Text.Trim();
                    this.UserId = res.user_id;

                    // Optional: show a success message
                    MessageBox.Show($"✅ Signed in as {this.UserFullName}!", "ClassPoint");

                    // Close the login form and signal success
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    dynamic res = JsonConvert.DeserializeObject(result);
                    lblStatus.Text = res.error ?? "Sign-in failed";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error: " + ex.Message;
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            // Optional: you can add validation here
        }
    }
}
