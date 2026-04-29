using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LIB_Management_System
{
    public static class EmailService
    {
        private static SmtpClient smtpClient;

        // Initialize SMTP Client
        static EmailService()
        {
            try
            {
                smtpClient = new SmtpClient(EmailConfig.SmtpServer, EmailConfig.SmtpPort)
                {
                    Credentials = new NetworkCredential(EmailConfig.SenderEmail, EmailConfig.SenderPassword),
                    EnableSsl = EmailConfig.EnableSSL,
                    Timeout = EmailConfig.TimeoutSeconds * 1000
                };
            }
            catch (Exception ex)
            {
                LogEmailError("SMTP Initialization", "Failed to initialize SMTP client", ex.Message);
            }
        }

        /// <summary>
        /// Send welcome email to newly added student
        /// </summary>
        public static void SendStudentWelcomeEmail(string studentEmail, string studentName, string studentID)
        {
            if (string.IsNullOrEmpty(studentEmail))
            {
                LogEmailError("Student Welcome", studentName, "Email address is empty");
                return;
            }

            try
            {
                string subject = EmailConfig.Templates.StudentWelcomeSubject;
                string body = string.Format(EmailConfig.Templates.StudentWelcomeBody, studentName, studentID, studentEmail);

                SendEmail(studentEmail, subject, body);
            }
            catch (Exception ex)
            {
                LogEmailError("Student Welcome", studentEmail, ex.Message);
            }
        }

        /// <summary>
        /// Send welcome email to newly added lecturer
        /// </summary>
        public static void SendLecturerWelcomeEmail(string lecturerEmail, string lecturerName, string lecturerID)
        {
            if (string.IsNullOrEmpty(lecturerEmail))
            {
                LogEmailError("Lecturer Welcome", lecturerName, "Email address is empty");
                return;
            }

            try
            {
                string subject = EmailConfig.Templates.LecturerWelcomeSubject;
                string body = string.Format(EmailConfig.Templates.LecturerWelcomeBody, lecturerName, lecturerID, lecturerEmail);

                SendEmail(lecturerEmail, subject, body);
            }
            catch (Exception ex)
            {
                LogEmailError("Lecturer Welcome", lecturerEmail, ex.Message);
            }
        }

        /// <summary>
        /// Send department notification
        /// </summary>
        public static void SendDepartmentNotification(string recipientEmail, string departmentName, string building)
        {
            if (string.IsNullOrEmpty(recipientEmail))
            {
                LogEmailError("Department Notification", departmentName, "Email address is empty");
                return;
            }

            try
            {
                string subject = EmailConfig.Templates.DepartmentNotificationSubject;
                string body = string.Format(EmailConfig.Templates.DepartmentNotificationBody, departmentName, building);

                SendEmail(recipientEmail, subject, body);
            }
            catch (Exception ex)
            {
                LogEmailError("Department Notification", recipientEmail, ex.Message);
            }
        }

        /// <summary>
        /// Send module notification
        /// </summary>
        public static void SendModuleNotification(string recipientEmail, string moduleName, string credits, string courseName)
        {
            if (string.IsNullOrEmpty(recipientEmail))
            {
                LogEmailError("Module Notification", moduleName, "Email address is empty");
                return;
            }

            try
            {
                string subject = EmailConfig.Templates.ModuleNotificationSubject;
                string body = string.Format(EmailConfig.Templates.ModuleNotificationBody, moduleName, credits, courseName);

                SendEmail(recipientEmail, subject, body);
            }
            catch (Exception ex)
            {
                LogEmailError("Module Notification", recipientEmail, ex.Message);
            }
        }

        /// <summary>
        /// Send course notification
        /// </summary>
        public static void SendCourseNotification(string recipientEmail, string courseName, string lecturerName, string duration)
        {
            if (string.IsNullOrEmpty(recipientEmail))
            {
                LogEmailError("Course Notification", courseName, "Email address is empty");
                return;
            }

            try
            {
                string subject = EmailConfig.Templates.CourseNotificationSubject;
                string body = string.Format(EmailConfig.Templates.CourseNotificationBody, courseName, lecturerName, duration);

                SendEmail(recipientEmail, subject, body);
            }
            catch (Exception ex)
            {
                LogEmailError("Course Notification", recipientEmail, ex.Message);
            }
        }

        /// <summary>
        /// Core email sending method
        /// </summary>
        private static void SendEmail(string recipientEmail, string subject, string body)
        {
            try
            {
                if (string.IsNullOrEmpty(EmailConfig.SenderPassword) || EmailConfig.SenderPassword == "YOUR_APP_PASSWORD_HERE")
                {
                    LogEmailError("Email Send", recipientEmail, "SMTP password not configured. Please update EmailConfig.cs with your App Password.");
                    return;
                }

                using (MailMessage mail = new MailMessage(EmailConfig.SenderEmail, recipientEmail))
                {
                    mail.Subject = subject;
                    mail.Body = body;
                    mail.IsBodyHtml = false;

                    smtpClient.Send(mail);
                    LogEmailSuccess(recipientEmail, subject);
                }
            }
            catch (Exception ex)
            {
                LogEmailError("Email Send", recipientEmail, ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Log successful email in database
        /// </summary>
        private static void LogEmailSuccess(string recipient, string subject)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
                {
                    string query = @"INSERT INTO EmailHistory 
                                    (Recipient, Subject, DateSent, Status, ErrorMessage) 
                                    VALUES (@recipient, @subject, @dateSent, @status, @errorMessage)";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@recipient", recipient);
                    cmd.Parameters.AddWithValue("@subject", subject);
                    cmd.Parameters.AddWithValue("@dateSent", DateTime.Now);
                    cmd.Parameters.AddWithValue("@status", "Success");
                    cmd.Parameters.AddWithValue("@errorMessage", "");

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to log email: {ex.Message}");
            }
        }

        /// <summary>
        /// Log failed email in database
        /// </summary>
        private static void LogEmailError(string emailType, string recipient, string errorMessage)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
                {
                    string query = @"INSERT INTO EmailHistory 
                                    (Recipient, Subject, DateSent, Status, ErrorMessage) 
                                    VALUES (@recipient, @subject, @dateSent, @status, @errorMessage)";
                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@recipient", recipient);
                    cmd.Parameters.AddWithValue("@subject", $"{emailType} - Failed");
                    cmd.Parameters.AddWithValue("@dateSent", DateTime.Now);
                    cmd.Parameters.AddWithValue("@status", "Failed");
                    cmd.Parameters.AddWithValue("@errorMessage", errorMessage);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to log error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get email history from database
        /// </summary>
        public static DataTable GetEmailHistory()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
                {
                    string query = "SELECT EmailID, Recipient, Subject, DateSent, Status, ErrorMessage FROM EmailHistory ORDER BY DateSent DESC";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to get email history: {ex.Message}");
                return new DataTable();
            }
        }
    }
}
