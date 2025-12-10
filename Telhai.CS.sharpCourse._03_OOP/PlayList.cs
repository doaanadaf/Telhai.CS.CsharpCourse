using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telhai.CS.sharpCourse.Services.Logging;


namespace Telhai.CS.sharpCourse._03_OOP
{
    public class PlayList
    {
        private List<string> songs;
        public String name;
        //private int count;

        public PlayList( ):this("NO NAME")
        {
            Logger.Log("In Empty Ctor", LogLevel.Debug);

        }
        public PlayList(string name)
        {
            // No Property with seter
            //this.name = name;
            name = name; //set
            songs = new List<string>();

        }

        public string Name
        {
            get { return name.ToUpper() ; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    name = "<NO PLAYLIST NAME>";
                }
                name = value;
            }
        }

        /// <summary>
        /// Auto Properties
        /// </summary>
        public int Id { get; set; }

        public int MyProperty { get; set; }
        /// <summary>
        /// Get The Count Of The Songss
        /// </summary>
        public int Count
        {
            get => songs.Count;
        }

        //public int Count => songs.Count;
    }
}
