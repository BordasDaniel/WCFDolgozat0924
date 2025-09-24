using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WCFDolgozat.Models;
using System.IO;

namespace WCFDolgozat.Controllers
{
    public class ParticipantsController
    {
        private List<Participants> Beolvas()
        {
            List<Participants> resztvevokLista = new List<Participants>();
            string fileHelye = @"C:\\Users\\bordasd\\source\\repos\\WCFDolgozat\\Participants.txt";

            try
            {
                using (StreamReader sr = new StreamReader(fileHelye))
                {
                  sr.ReadLine();
                  while (!sr.EndOfStream)
                  {
                        resztvevokLista.Add(new Participants(sr.ReadLine()));
                  }
                  Console.WriteLine("Sikeres beolvasás!");
                }

            } catch (Exception ex)
            {
                Console.WriteLine("Hiba történt: {0}", ex);
            }
            return resztvevokLista;
        }
        public List<Participants> ResztvevoListaja()
        {
            return Beolvas();
        }


    }
}