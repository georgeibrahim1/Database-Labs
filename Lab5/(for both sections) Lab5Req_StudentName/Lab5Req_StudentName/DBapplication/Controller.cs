using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Windows.Forms;

namespace DBapplication
{
    public class Controller
    {
        DBManager dbMan;
        public Controller()
        {
            dbMan = new DBManager();
        }

      public int insertAuther(int AID , string AName)
        {
            string query = $"insert into Author(AID,AName) values({AID},{AName})";
            return dbMan.ExecuteNonQuery(query);
        }


    public DataTable getAuthorPapers()
        {
            string query = $"SELECT * from Author LEFT JOIN Paper on (AID=AuthorID)";
            return dbMan.ExecuteReader(query);
        }


        public DataTable getAuthorPapersbyAID(int AID)
        {
            string query = $"SELECT DISTINCT PID,PTitle,JournalID,AuthorID from Author, Paper where AuthorID={AID}";
            return dbMan.ExecuteReader(query);
        }

        public int deletePapers(int AID)
        {
            string query = $"Delete from Paper where AuthorID={AID}";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable getAllPapersss()
        {
            string query = $"Select PTitle,COUNT(*) AS NUMC FROM Paper , Cite WHERE Paper1 = PID Group by PTitle ORDER by NUMC";
            return dbMan.ExecuteReader(query);
        }

        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }


             
    }
}