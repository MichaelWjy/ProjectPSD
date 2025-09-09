using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Repositories
{
    public class UserRepository
    {
        private Database1Entities2 db = SingletonDatabase.GetInstance().db;

        public MsUser finduserbyemail(string email)
        {
            return db.MsUsers.Where(x => x.UserEmail == email).FirstOrDefault();
        }

        public MsUser finduserbyID(int id)
        {
            return db.MsUsers.Find(id);
        }

        public void addUser(MsUser user)
        {
            db.MsUsers.Add(user);
            db.SaveChanges();
        }

        public void updatePassword(MsUser user, string password)
        {
            user.UserPassword = password;
            db.SaveChanges();
        }
    }
}