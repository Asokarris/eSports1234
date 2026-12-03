using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using System.Threading.Tasks;

namespace eSports
{
    public class Tournament
    {
        private int m_Id;
        private string m_Name;
        private string m_Game; // The game that the tournament is for (e.g., League of Legends, Dota 2, etc.)
        private List<Team> m_Teams;
        private List<Match> m_Matchs;
        private MatchLayout m_Layout;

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

        public string Game
        {
            get { return m_Game; }
            set { m_Game = value; }
        }

        public List<Team> Teams
        {
            get { return m_Teams; }
            set { m_Teams = value; }
        }

        public List<Match> Matchs
        {
            get { return m_Matchs; }
            set { m_Matchs = value; }
        }

        public MatchLayout Layout
        {
            get { return m_Layout; }
            set { m_Layout = value; }
        }

        public Tournament()
        {
            m_Teams = new List<Team>();
            m_Matchs = new List<Match>();
        }

        public Tournament(int id, string name, string game, List<Team> teams, List<Match> matchs)
        {
            ID = id;
            Name = name;
            Game = game;
            Teams = teams;
            Matchs = matchs;
            if (!DataBase.TournamentsIDs.Contains(id))
                DataBase.TournamentsIDs.Add(id);
        }
    }

    public class MatchLayout
    {
        private string m_Name;
        private string m_Type; //Custom, Competitive, etc
        private List<Stats> m_Stats = new List<Stats>();
        private bool m_ShowLevel;
        private bool m_ShowAvatar;
        private bool m_ShowRole;
        private bool m_ShowMVP;

        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }

        public string Type
        {
            get { return m_Type; }
            set { m_Type = value; }
        }

        public List<Stats> Stats
        {
            get { return m_Stats; }
            set { m_Stats = value; }
        }

        public bool ShowLevel
        {
            get { return m_ShowLevel; }
            set { m_ShowLevel = value; }
        }

        public bool ShowAvatar
        {
            get { return m_ShowAvatar; }
            set { m_ShowAvatar = value; }
        }

        public bool ShowRole
        {
            get { return m_ShowRole; }
            set { m_ShowRole = value; }
        }

        public bool ShowMVP
        {
            get { return m_ShowMVP; }
            set { m_ShowMVP = value; }
        }

    }

    public class Stats
    {
        private string m_Key;
        private string m_Header;
        private int m_Width = 50;
        private string m_Format = "0";
        private bool m_Visible = true;


        

        public string Key
        {
            get { return m_Key; }
            set { m_Key = value; }
        }

        public string Header
        {
            get { return m_Header; }
            set { m_Header = value; }
        }

        public int Width
        {
            get { return m_Width; }
            set { m_Width = value; }
        }

        public string Format
        {
            get { return m_Format; }
            set { m_Format = value; }
        }

        public bool Visible
        {
            get { return m_Visible; }
            set { m_Visible = value; }
        }

        public Stats() { }

        public Stats(string header)
        {
            Key = string.IsNullOrEmpty(header) ? "" : header.Substring(0, 1).ToUpper();
            Header = header;
        }
    }
}
