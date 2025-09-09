using ProjectGroup1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectGroup1.Repositories
{
    public class SingletonDatabase
    {
        private static SingletonDatabase instance;
        public Database1Entities2 db;

        private SingletonDatabase()
        {
            db = new Database1Entities2();
        }

        public static SingletonDatabase GetInstance()
        {
            if (instance == null)
            {
                instance = new SingletonDatabase();
            }
            return instance;
        }
    }
}