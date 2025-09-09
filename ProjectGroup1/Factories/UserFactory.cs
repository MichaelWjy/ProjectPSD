using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Factories
{
    public class UserFactory
    {
        public MsUser createUser(string username, string password, string email, DateTime dob, string gender, string role)
        {
            return new MsUser()
            {
                UserName = username,
                UserPassword = password,
                UserEmail = email,
                UserDOB = dob,
                UserGender = gender,
                UserRole = role
            };
        }
    }
}