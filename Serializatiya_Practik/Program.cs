using System.Text.Json;
using System.Xml.Serialization;

namespace Serializatiya_Practik
{
    public class Program
    {
        [XmlRoot("Data.Root")]
        public class DataRoot()
        {
            [XmlArray("Data.Root.Names")]
            [XmlArrayItem("Name")]
            public string[] Names;

            [XmlElement(typeof(DataEntry))]
            [XmlElement(typeof(DataX))]
            public DataEntry[] Entry;
        }

        [XmlType("Data.Entry")]
        public class DataEntry()
        {
            [XmlAttribute]
            public string LinkedEntry;
            [XmlElement("Data.Name")]
            public string Name;
        }

        [XmlType("Data_x0023_ExtendedEntry")]
        public class DataX():DataEntry
        {
            [XmlElement("Data_x0023_Extended")]
            public string X;
        }

        static void Main(string[] args)
        {
            var xmlFile = """
            <?xml version="1.0" encoding="utf-8"?>
          <Data.Root xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema">
               <Data.Root.Names>
                 <Name>Name1</Name>
                 <Name>Name2</Name>
                 <Name>Name3</Name>
               </Data.Root.Names>
            <Data.Entry LinkedEntry="Name1">
                <Data.Name>Name2</Data.Name>
            </Data.Entry>
            <Data_x0023_ExtendedEntry LinkedEntry="Name2">
               <Data.Name>Name1</Data.Name>
               <Data_x0023_Extended>NameOne</Data_x0023_Extended>
            </Data_x0023_ExtendedEntry>
          </Data.Root>
          """;

            


            var dataroot = new DataRoot()
            {
                Names = new string[] { "Name1", "Name2", "Name3" }
            };
            dataroot.Entry = new DataEntry[2];
            dataroot.Entry[0] = new DataEntry();
            dataroot.Entry[0].LinkedEntry = dataroot.Names[0];
            dataroot.Entry[0].Name = dataroot.Names[1];

            dataroot.Entry[1] = new DataX() 
            {
                LinkedEntry = dataroot.Names[1],
                Name = dataroot.Names[0],
                X= "NaneOne"
            };
         
            //var serializer = new XmlSerializer(typeof(DataRoot));
            //serializer.Serialize(Console.Out, dataroot);

            
            var jsonFile = "{\"Current\":{ \"Time\": \"2023-06-18T20:35:06.722127+04:00\", \"Temperature\":29 , \"Weathercode\": 1, \"Windspeed\" : 2.1, \"Winddirection\" : 1}, \"History\": [{ \"Time\":\"2023-06-17T20:35:06.77707+04:00\", \"Temperature\": 29, \"Weathercode\": 2, \"Windspeed\" : 2.4 , \"Winddirection\":1},{ \"Time\": \"2023-06-16T20:35:06.777081+04:00\", \"Temperature\":22 , \"Weathercode\": 2, \"Windspeed\" : 2.4, \"Winddirection\":1},{ \"Time\": \"2023-06-15T20:35:06.777082+04:00\", \"Temperature\": 21, \"Weathercode\": 4, \"Windspeed\":2.2 ,\"Winddirection\":1}]}";
             var obj = JsonSerializer.Deserialize<WeatherInfo>(jsonFile);
            Console.ReadLine();
        
        }
        
       

    }
    public class Weather
    {
        public DateTime Time { get; set; }
        public double Temperature { get; set; }
        public int Weathercode { get; set; }
        public double Windspeed { get; set; }
        public int Winddirection { get; set; }

    }

    public class WeatherInfo
    {
        public Weather Current { get; set; }
        public List<Weather> HIstory { get; set; } = new List<Weather>();
    }
}
