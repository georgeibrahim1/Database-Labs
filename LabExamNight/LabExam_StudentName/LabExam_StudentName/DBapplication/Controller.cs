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

      
        public void TerminateConnection()
        {
            dbMan.CloseConnection();
        }

        public DataTable GetJournals()
        {
            string query = $"SELECT * FROM Journal";
            return dbMan.ExecuteReader(query);
        }

        public int insertPaper(int PID , string PTitle , int? JounralID)
        {
            string query = "";
            if(JounralID == -1 || JounralID == null)
            {
                query = $"INSERT INTO Paper(PID,PTitle) VALUES({PID}, {PTitle})";
            } else
            {
                query = $"INSERT INTO Paper VALUES({PID}, {PTitle}, {JounralID})";
            }
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable getAuthors()
        {
            string query = $"SELECT AName, COUNT(*) AS NUM_OF_PAPERS FROM Write,Author WHERE AuthorID=AID GROUP BY AName ORDER BY NUM_OF_PAPERS DESC";
            return dbMan.ExecuteReader(query);
        }

        public DataTable getPapers()
        {
            string query = $"SELECT * FROM Paper";
            return dbMan.ExecuteReader(query);
        }

        public object getJID(int PID)
        {
            string query = $"SELECT JournalID FROM Paper where PID={PID}";
            return dbMan.ExecuteScalar(query);
        }

        public int updatetheJID(int PID, int JID)
        {
            string query = $"UPDATE Paper SET JournalID = {JID} WHERE PID={PID}";
            return dbMan.ExecuteNonQuery(query);
        }
             
    }
}
