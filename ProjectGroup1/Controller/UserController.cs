using ProjectGroup1.Handler;
using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Controller
{
    public class UserController
    {
        public static string validateEmailandPassword(string email, string password)
        {
            if (UserHandler.checkingEmail(email))
            {
                return "Email doesn't exist";
            }
            if (!UserHandler.checkingPassword(email, password))
            {
                return "Wrong password";
            }
            return "";
        }

        public static string validateRegisterandAddUser(string email, string username, string pass, string confirm, bool male, bool female, DateTime dob)
        {

            if (!email.Contains("@gmail.com"))
            {
                return "Wrong email format";
            }

            if (UserHandler.getUserByEmail(email) != null)
            {
                return "Email already exist";
            }

            if (username.Length < 3 || username.Length > 25)
            {
                return "Username must be 3 - 25 character";
            }

            if (pass.Length < 8 || pass.Length > 20)
            {
                return "Password must be 8 - 20 character";
            }
            else
            {
                for (int i = 0; i < pass.Length; i++)
                {
                    if (!char.IsLetterOrDigit(pass[i]))
                    {
                        return "Password must be alphanumeric";
                    }
                }
            }

            if (!pass.Equals(confirm))
            {
                return "Password and confirmation must be same";
            }

            if (!male && !female)
            {
                return "Please select a gender";
            }

            if (dob.Year >= 2010 || dob == DateTime.MinValue)
            {
                return "DOB must earlier than 01-01-2010";
            }

            string gender = male ? "Male" : "Female";
            UserHandler.addCustomerToDb(email, username, pass, gender, dob);

            return "";

        }

        public static string validateChangePassword(int id, string old, string newpass, string confirm)
        {
            string userpass = UserHandler.getUserByID(id).UserPassword;

            if (!old.Equals(userpass))
            {
                return "Wrong password";
            }

            if (newpass.Length < 8 || newpass.Length > 20)
            {
                return "Password must be 8 - 20 character";
            }
            else
            {
                for (int i = 0; i < newpass.Length; i++)
                {
                    if (!char.IsLetterOrDigit(newpass[i]))
                    {
                        return "Password must be alphanumeric";
                    }
                }
            }

            if (!newpass.Equals(confirm))
            {
                return "Please confirm your password (Must be same with New Password)";
            }

            UserHandler.changeNewPassword(id, newpass);

            return "Change password succesfull";

        }

        public static MsUser getUserbyEmail(string email)
        {
            return UserHandler.getUserByEmail(email);
        }

        public static MsUser getUserByID(int id)
        {
            return UserHandler.getUserByID(id);
        }
    }
}