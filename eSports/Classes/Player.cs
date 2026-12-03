using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using System.Threading.Tasks;
using System.Drawing;

namespace eSports
{
    public class Player
    {
        #region General Properties
            private int m_Id;
            private string m_Name;
            private string m_Nickname;
            private int m_Age;
            private List<int> m_Points = new List<int>();
        #endregion

        #region Custom Properties
            private Image m_Avatar;
        #endregion

        #region General Getters Setters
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

        public string NickName
        {
            get { return m_Nickname; }
            set { m_Nickname = value; }
        }

        public int Age
        {
            get { return m_Age; }
            set { m_Age = value; }
        }

        public List<int> Points
        {
            get { return m_Points; }
            set { m_Points = value; }
        }
        #endregion

        #region Custom Getters Setters
        [JsonIgnore, XmlIgnore]
        public Image Avatar
        {
            get { return m_Avatar; }
            set { m_Avatar = value; }
        }

        #endregion

        public Player()
        {}


        public Player(int id, string name, string nickname, int age)
        {
            ID = id;
            Name = name;
            NickName = nickname;
            Age = age;
            if(!DataBase.PlayersIDs.Exists(p => p.ID == id))
            {
                DataBase.PlayersIDs.Add(this);
            }
        }
        public Player(Player player)
        {
            ID = player.ID;
            Name = player.Name;
            NickName = player.NickName;
            Age = player.Age;
            Points = player.Points == null ? new List<int>() : new List<int>(player.Points);
        }
    }
}
