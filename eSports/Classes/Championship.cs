using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eSports
{
    public class Championship
    {
        private int m_Id;
        private string m_Name;
        private int m_Year;
        private List<Tournament> m_Tournaments = new List<Tournament>();

        //fiz rebuild ao projeto todo

        public int ID
        {
            get { return m_Id; }
            set { m_Id = value; }
        }

        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        public int Year
        {
            get { return m_Year; }
            set { m_Year = value; }
        }

        public List<Tournament> Tournaments
        {             
            get { return m_Tournaments; }
            set { m_Tournaments = value; }
        }


        public Championship() { }

        public Championship(int id, string name, int year, List<Tournament> tournaments)
        {
            ID = id;
            Name = name;
            Year = year;
            Tournaments = tournaments;
        }
    }
}
