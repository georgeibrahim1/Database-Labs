using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{

    public class Controller
    {

        DBManager dbMan;

        public Controller()
        {
            dbMan = new DBManager();
        }

        public int insertEmployee(int SSN, string Fname, string Minit, string Lname, string Address, int Dno)
        {
            string query = $"INSERT INTO Employee(Fname,Minit,Lname,SSN,Address,Dno) VALUES({Fname} ,{Minit}, {Lname}, {SSN} , {Address} , {Dno})";
            return dbMan.ExecuteNonQuery(query);
        }

        public int deleteEmployee(int SSN)
        {
            string query = $"DELETE FROM Employee WHERE SSN={SSN}";
            return dbMan.ExecuteNonQuery(query);
        }

        public int updateProject(string Pname, int Pnum, int Dnum)
        {
            string query = $"UPDATE Project SET Pname={Pname}, Dnum={Dnum} WHERE Pnumber={Pnum}";
            return dbMan.ExecuteNonQuery(query);
        }

        public int getCountEmployeeDueToDno(int Dno)
        {
            string query = $"SELECT COUNT(*) From Employee where Dno={Dno}";
            return (int)dbMan.ExecuteScalar(query);
        }

        public DataTable getAllInfo(int Pno)
        {
            string query = $"select Hours,Fname,Minit,Lname,SSN,Address,Dno,Sex,Salary,Bdate,Super_SSN from Employee,Works_On where Pno={Pno} and SSN=Essn ";
            return dbMan.ExecuteReader(query);
        }

        public double sumHours(int Pno)
        {
            string query = $"Select sum(Hours) from Works_On where Pno={Pno}";
            return (double)dbMan.ExecuteScalar(query);
        }
    }


}
