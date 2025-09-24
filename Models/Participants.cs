using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WCFDolgozat.Models
{
    [DataContract]
    public class Participants
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public int Age { get; set; }
        [DataMember]
        public double AverageScore { get; set; }

        public Participants(string sor)
        {
            string[] reszek = sor.Split(';');
            Id = int.Parse(reszek[0]);
            Name = reszek[1];
            Age = int.Parse(reszek[2]);
            AverageScore = double.Parse(reszek[3]);
        }
    }
}