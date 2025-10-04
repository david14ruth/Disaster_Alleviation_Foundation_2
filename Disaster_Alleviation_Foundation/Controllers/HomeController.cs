using Disaster_Alleviation_Foundation.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using System.Reflection;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Data;
using Microsoft.Win32;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace Disaster_Alleviation_Foundation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public DateTime DateTime { get; private set; }
        public string connection = "Data Source=BERKA\\SQLEXPRESS;Initial Catalog=Disaster_Alleviation_Foundation;Integrated Security=True;Trust Server Certificate=True";
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Registration()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string Email, string Password)
        {
            TempData["Success"] = "Logged in (stub).";
            return RedirectToAction("Index");
        }

        // [HttpGet]
        public IActionResult Profile()
        {
            HttpContext.Session.GetString("Email");
            HttpContext.Session.GetString("Username");
            ViewBag.email = HttpContext.Session.GetString("Email").ToString();
            ViewBag.usename = HttpContext.Session.GetString("Username").ToString();
            return View();
        }
        //[HttpPost]


        // ---------------- INCIDENTS ----------------
        // [HttpGet]
        public IActionResult List()
        {
            List<Dictionary<string, object>> incidents = new List<Dictionary<string, object>>();

            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();

                string query = "SELECT * FROM Incidents";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var row = new Dictionary<string, object>();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = reader.GetValue(i);
                            }

                            incidents.Add(row);
                        }
                    }
                }
            }

            // ✅ Serialize all rows to JSON
            string jsonResult = JsonConvert.SerializeObject(incidents, Formatting.Indented);

            //JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonResult);
            ViewBag.incidents = incidents;
            // Option 1: Return JSON directly
            return View();

            // Option 2: If you want to pass JSON into a View instead
            // ViewBag.IncidentsJson = jsonResult;
            // return View();
        }

        //[HttpGet]
        public IActionResult Create() => View();



        // ---------------- DONATIONS ----------------
        // [HttpGet]
        public IActionResult DonationsList()
        {

            List<Dictionary<string, object>> incidents = new List<Dictionary<string, object>>();

            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();

                string query = "select * from Donations";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var row = new Dictionary<string, object>();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = reader.GetValue(i);
                            }

                            incidents.Add(row);
                        }
                    }
                }
            }

            // ✅ Serialize all rows to JSON
            string jsonResult = JsonConvert.SerializeObject(incidents, Formatting.Indented);

            //JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonResult);
            ViewBag.donation = incidents;
            // Option 1: Return JSON directly
            return View();
        }

       // [HttpGet]
        public IActionResult DonationCreate() => View();

    

        // ---------------- VOLUNTEERS ----------------
       // [HttpGet]
        public IActionResult VolunteersList()
        {
            

                List<Dictionary<string, object>> Volunteer = new List<Dictionary<string, object>>();

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    string query = "select * from Volunteers";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var row = new Dictionary<string, object>();

                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    row[reader.GetName(i)] = reader.GetValue(i);
                                }

                                 Volunteer.Add(row);
                            }
                        }
                    }
                }

                // ✅ Serialize all rows to JSON
                string jsonResult = JsonConvert.SerializeObject(Volunteer, Formatting.Indented);

                //JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonResult);
                ViewBag.volunteer = Volunteer;
                // Option 1: Return JSON directly
                return View();
            

        }

        // [HttpGet]
        public IActionResult VolunteersRegister() => View();


        [HttpPost]
        public IActionResult Register(RegistrationViewModel register)
        {
            if (ModelState.IsValid)
            {
                string Username = register.FullName; 
                string Password = register.Password;
                DateTime = DateTime.Now;
                string Email = register.Email;

                SqlConnection conn = new SqlConnection (connection);
                conn.Open();
                string query = "INSERT INTO Users (Username, PasswordHash, Role, CreatedAt, Email) VALUES (@Username, @PasswordHash, @Role, @CreatedAt,@Email)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", register.FullName);
                    cmd.Parameters.AddWithValue("@PasswordHash", register.Password); // implement hashing!
                    cmd.Parameters.AddWithValue("@Role", "User");
                    cmd.Parameters.AddWithValue("@CreatedAt", DateTime);
                    cmd.Parameters.AddWithValue("@Email", register.Email);

                    cmd.ExecuteNonQuery();
                    
                }
                TempData["Success"] = "Registration successful!";
                return RedirectToAction("Login");
            }

            return RedirectToAction("Registration");
        }

        [HttpPost]
        [HttpPost]
        public IActionResult Login_(LoginViewModel register)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // ✅ Match correct parameters
                    string query = "SELECT * FROM Users WHERE PasswordHash = @PasswordHash AND Email = @Email";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Hash the password before comparing (replace HashPassword with your method)
                        //string hashedPassword = HashPassword(register.Password);

                        cmd.Parameters.AddWithValue("@PasswordHash", register.Password);
                        cmd.Parameters.AddWithValue("@Email", register.Email);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows) // ✅ This is enough to check if user exists
                            {
                                // You can also read user details if needed
                                reader.Read();
                                string username = reader["Username"].ToString();
                                string userId = reader["UserId"].ToString();

                                // Store user session
                                HttpContext.Session.SetString("Email", register.Email);
                                HttpContext.Session.SetString("Username", username);
                                HttpContext.Session.SetString("UserId", userId);

                                TempData["Success"] = "Login successful!";
                                return RedirectToAction("Index");
                            }
                            else
                            {
                                TempData["Error"] = "Invalid email or password.";
                                return RedirectToAction("Login");
                            }
                        }
                    }
                }
            }

            TempData["Error"] = "Invalid input data.";
            return RedirectToAction("Login");
        }

        public IActionResult Profile_1(LoginViewModel register)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // ✅ Match correct parameters
                    string query = "Update Users set PasswordHash = PasswordHash ,Email = Email where PasswordHash = @PasswordHash and Email =@Email";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Hash the password before comparing (replace HashPassword with your method)
                        //string hashedPassword = HashPassword(register.Password);

                        cmd.Parameters.AddWithValue("@PasswordHash", register.Password);
                        cmd.Parameters.AddWithValue("@Email", register.Email);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows) // ✅ This is enough to check if user exists
                            {
                                // You can also read user details if needed
                                reader.Read();
                                string username = reader["Username"].ToString();

                                // Store user session
                                HttpContext.Session.SetString("Email", register.Email);
                                HttpContext.Session.SetString("Username", username);

                                TempData["Success"] = "Login successful!";
                                return RedirectToAction("Index");
                            }
                            else
                            {
                                TempData["Error"] = "Invalid email or password.";
                                return RedirectToAction("Login");
                            }
                        }
                    }
                }
            }

            TempData["Error"] = "Invalid input data.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult CreateIncident(CreateIncident incident)
        {
            if (ModelState.IsValid)
            {
                int userId =int.Parse( HttpContext.Session.GetString("UserId"));

                SqlConnection conn = new SqlConnection(connection);
                conn.Open();
                string query = "insert into Incidents(Title, Description, DateReported, ReportedBy, Location, Severity) values(@Title, @Description, @DateReported, @ReportedBy, @Location, @Severity)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", incident.Title);
                    cmd.Parameters.AddWithValue("@Description", incident.Description); // implement hashing!
                    cmd.Parameters.AddWithValue("@DateReported", incident.DateOccurred);
                    cmd.Parameters.AddWithValue("@ReportedBy", userId);
                    cmd.Parameters.AddWithValue("@Location", incident.Location);
                    cmd.Parameters.AddWithValue("@Severity", incident.Severity);

                  
                    cmd.ExecuteNonQuery();

                }
                TempData["Success"] = "Registration successful!";
                return RedirectToAction("List");
            }

            return RedirectToAction("Index");
        }

        public IActionResult CreateDonation(DonateCreateViewModel donate)
        {
            if (ModelState.IsValid)
            {
                
                DateTime = DateTime.Now;
                int userId = int.Parse(HttpContext.Session.GetString("UserId"));

                SqlConnection conn = new SqlConnection(connection);
                conn.Open();
                string query = "insert into Donations(ResourceType,Quantity,DateDonated,DonatedBy) Values(@ResourceType, @Quantity, @DateDonated, @DonatedBy )";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ResourceType", donate.ResourceType);
                    cmd.Parameters.AddWithValue("@Quantity", donate.Quantity); // implement hashing!
                    cmd.Parameters.AddWithValue("@DateDonated", DateTime);
                    cmd.Parameters.AddWithValue("@DonatedBy", userId);
                   

                    cmd.ExecuteNonQuery();

                }
                TempData["Success"] = "Registration successful!";
                return RedirectToAction("DonationsList");
            }

            return RedirectToAction("Index");
        }

        

         public IActionResult RegisterVolunteer(VolunteersCreateViewModel volunteers)
        {
            if (ModelState.IsValid)
            {

                DateTime = DateTime.Now;
                int userId = int.Parse(HttpContext.Session.GetString("UserId"));

                SqlConnection conn = new SqlConnection(connection);
                conn.Open();
                string query = "insert into Volunteers(Name,Skill,DateJoined,UserId) Values(@Name, @Skill, @DateJoined, @UserId )";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", volunteers.FullName);
                    cmd.Parameters.AddWithValue("@Skill", volunteers.Skills); // implement hashing!
                    cmd.Parameters.AddWithValue("@DateJoined", DateTime);
                    cmd.Parameters.AddWithValue("@UserId", userId);


                    cmd.ExecuteNonQuery();

                }
                TempData["Success"] = "Registration successful!";
                return RedirectToAction("VolunteersList");
            }

            return RedirectToAction("Index");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
