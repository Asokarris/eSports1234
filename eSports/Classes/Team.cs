using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace eSports
{
    public class Team
    {
        private int m_Id;
        private string m_Name;
        private string m_Country;
        private List<Player> m_Players = new List<Player>();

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

        public string Country
        {
            get { return m_Country; }
            set { m_Country = value; }
        }

        public List<Player> Players
        {   
            get { return m_Players; }
            set { m_Players = value; }
        }

        public Team() { }

        public Team(int id, string name, string country, List<Player> players)
        {
            ID = id;
            Name = name;
            Country = country;
            Players = players;
            if(!DataBase.TeamsIDs.Exists(t => t.ID == id))
            {
                DataBase.TeamsIDs.Add(this);
            }
        }

        public Team(Team team)
        {
            ID = team.ID;
            Name = team.Name;
            Country = team.Country;
            Players = team.Players;
        }
    }

}