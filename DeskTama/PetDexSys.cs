using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static DeskTama.PetSys;

namespace DeskTama
{
    public class PetDexSys
    {
        public class PetDex
        {
            public bool Egg { get; set; } = false;
            public bool Baby1 { get; set; } = false;
            public bool Baby2 { get; set; } = false;
            public bool Adult1 { get; set; } = false;
            public bool Adult2 { get; set; } = false;
        }
        public PetDex Dex { get; set; } = new PetDex();
        public void Save()
        {
            string dexOutput = "";
            dexOutput += "<PetDex>\n";
            dexOutput += $"  <Pet>\n";
            dexOutput += $"    <Egg>{Dex.Egg}</Egg>\n";
            dexOutput += $"    <Baby1>{Dex.Baby1}</Baby1>\n";
            dexOutput += $"    <Baby2>{Dex.Baby2}</Baby2>\n";
            dexOutput += $"    <Adult1>{Dex.Adult1}</Adult1>\n";
            dexOutput += $"    <Adult2>{Dex.Adult2}</Adult2>\n";
            dexOutput += $"  </Pet>\n";
            dexOutput += "</PetDex>\n";
            File.WriteAllText(Path.Combine(PetSys.ProjectDirectory, "PetDex.xml"), dexOutput);
        }
        public void Load()
        {
            try
            {
                string dexOutput = File.ReadAllText(Path.Combine(PetSys.ProjectDirectory, "PetDex.xml"));
                XElement dexXElement = XElement.Parse(dexOutput);
                Dex = (from item in dexXElement.Descendants("Pet")
                          select new PetDex()
                          {
                              Egg = (bool)item.Element("Egg"),
                              Baby1 = (bool)item.Element("Baby1"),
                              Baby2 = (bool)item.Element("Baby2"),
                              Adult1 = (bool)item.Element("Adult1"),
                              Adult2 = (bool)item.Element("Adult2")
                          }).FirstOrDefault();
            }
            catch (Exception ex)
            {
                Save(); 
            }
        }
    }
}   