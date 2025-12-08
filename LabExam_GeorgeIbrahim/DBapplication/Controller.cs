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

        public DataTable getActros()
        {
            string query = $"SELECT * FROM Actor";
            return dbMan.ExecuteReader(query);
        }

        public int add_actor(int AID,string AName , int Age)
        {
            string query = "";
            if(Age == -1)
            {
                query = $"INSERT INTO Actor(AID,AName) VALUES({AID},{AName})";
            } else
            {
                query = $"INSERT INTO Actor(AID,AName,Age) VALUES({AID},{AName},{Age})";
            }

            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable getMovie()
        {
            string query = $"SELECT * from Movie";
            return dbMan.ExecuteReader(query);
        }

        public DataTable getActs()
        {
            string query = $"SELECT * from Acts_In";
            return dbMan.ExecuteReader(query);
        }

        public int updateLead(int AID,int MID)
        {
            string query = $"UPDATE Movie SET LeadActor={AID} WHERE MID={MID}";
            return dbMan.ExecuteNonQuery(query);
        }

        public int updateNonLead(int AID, int MID)
        {
            string query = $"INSERT INTO Acts_In VALUES({MID},{AID})";
            return dbMan.ExecuteNonQuery(query);
        }

        public DataTable getMovieActors()
        {
            string query = $"SELECT MTitle,AName,count(*) AS NON_LEAD_NUM FROM Movie,Acts_In,Actor WHERE LeadActor=AID AND MovieID=MID GROUP BY MTitle,AName ORDER BY NON_LEAD_NUM DESC";
            return dbMan.ExecuteReader(query);
        }

    }
}
