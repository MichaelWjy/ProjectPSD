using ProjectGroup1.Factories;
using ProjectGroup1.Models;
using ProjectGroup1.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Handler
{
    public class UserHandler
    {
        private static UserRepository userRepo = new UserRepository();
        private static UserFactory userFactory = new UserFactory();

        public static bool checkingEmail(string email)
        {
            if (userRepo.finduserbyemail(email) == null)
            {
                return true;
            }
            return false;
        }

        public static bool checkingPassword(string email, string password)
        {
            MsUser user = userRepo.finduserbyemail(email);
            if (user.UserPassword.Equals(password))
            {
                return true;
            }
            return false;
        }

        public static MsUser getUserByEmail(string email)
        {
            return userRepo.finduserbyemail(email);
        }

        public static void addCustomerToDb(string email, string username, string pass, string gender, DateTime dob)
        {
            userRepo.addUser(userFactory.createUser(username, pass, email, dob, gender, "Customer"));
        }

        public static MsUser getUserByID(int id)
        {
            return userRepo.finduserbyID(id);
        }

        public static void changeNewPassword(int userid, string newpass)
        {
            MsUser user = userRepo.finduserbyID(userid);
            userRepo.updatePassword(user, newpass);
        }
    }
}