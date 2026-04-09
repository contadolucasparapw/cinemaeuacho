using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace cinemaeuacho.models
{
    internal class Tickests
    {
        private string movie;
        private string description;
        private string time;
        private string place;
        private int price;

        public string getMovie()
        {
            return movie;
        }
        public void setName(string movie)
        {
            this.movie = movie;
        }

        public string getDescription()
        {
            return description;
        }

        public void setDescription(string description)
        { this.description = description; }

        public string getTime()
        {
            return time;
        }
        public void setTime(string time)
        {
            this.time = time;
        }

        public string getPlace()
        {
            return place;
        }

        public void setPlace(string place)
        {
            this.place = place;
        }

        public int getPrice()
        {
            return price;
        }

        public void setPrice(int price)
        {
            this.price = price;
        }
    }
}