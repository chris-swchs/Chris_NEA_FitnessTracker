using NEA.Models.Entities;
using NEA.Properties;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Windows.Forms;
using System.Xml.Schema;
using System.Linq;
using static NEA.Services.ApplicationClock;

namespace NEA.Services
{
    public static class ProgressAnalysi  
    {
        private static DatabaseManager db;

        public static void SendDatabase(DatabaseManager DB)
        {
            db = DB;
        }

        public static void RunAlgorithm()
        {
            
        }
    }
}
