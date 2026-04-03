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
         
            var serializer = new XmlSerializer(typeof(DataRoot));
            serializer.Serialize(Console.Out, dataroot);
            
        }
    }
}
