using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eSports
{
    public class Match
    {
        private int m_Id;
        private DateTime m_DateMatch;
        private Team m_TeamHouse;
        private Team m_TeamVisitor;
        private int m_ResultTeamHouse;
        private int m_ResultTeamVisitor;  

        public int ID
        {
            get { return m_Id; }
            set { m_Id = value; }
        }
        public DateTime DateMatch
        {
            get { return m_DateMatch; }
            set { m_DateMatch = value; }
        }

        public Team TeamHouse
        {
            get { return m_TeamHouse; }
            set { m_TeamHouse = value; }
        }

        public Team TeamVisitor
        {
            get { return m_TeamVisitor; }
            set { m_TeamVisitor = value; }
        }

        public int ResultTeamHouse
        {
            get { return m_ResultTeamHouse; }
            set { m_ResultTeamHouse = value; }
        }

        public int ResultTeamVisitor
        {
            get { return m_ResultTeamVisitor; }
            set { m_ResultTeamVisitor = value; }
        }

        public Match()
        { }
        
        public Match(int id, DateTime datematch, Team teamhouse, Team visitor, int resultteamhouse, int resultteamvisitor)
        {
            ID = id;
            DateMatch = datematch;
            TeamHouse = teamhouse;
            TeamVisitor = visitor;
            ResultTeamHouse = resultteamhouse;
            ResultTeamVisitor = resultteamvisitor;
            if (!DataBase.MatchersIDs.Contains(id))
                DataBase.MatchersIDs.Add(id);
        }

    }
}
