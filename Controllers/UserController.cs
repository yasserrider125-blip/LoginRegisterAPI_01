using System.Linq;
using System.Web.Http;
using LoginRegisterAPI.Model; // adjust namespace
using System.Data.SqlClient;
using System.Configuration;
using LoginRegisterAPI.Model;
using Microsoft.AspNetCore.Mvc;

public class UserController : ApiController 
{
    string connectionString = ConfigurationManager.ConnectionStrings["UserDB"].ConnectionString;

    [HttpPost]
    [Route("api/user/register")]
    public IHttpActionResult Register(User user)
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string query = "INSERT INTO Users (Name, Email, Password) VALUES (@Name, @Email, @Password)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            con.Open();
            cmd.ExecuteNonQuery();
        }
        return Ok("User Registered");
    }

    [HttpPost]
    [Route("api/user/login")]
    public IHttpActionResult Login(User user)
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Users WHERE Email=@Email AND Password=@Password";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            con.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            if (rdr.HasRows)
                return Ok("Login Successful");
            else
                return BadRequest("Invalid credentials");
        }
    }
}