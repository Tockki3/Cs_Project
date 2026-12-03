using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace DeskTama
{
    public class PetSys
    {
        public class PetStatus
        {
            public int Hunger { get; set; } = 50;
            public int MaxHunger { get; set; } = 100;
            public int FeedCount { get; set; } = 0;

            public int Fun { get; set; } = 50;
            public int MaxFun { get; set; } = 100;
            public int PlayCount { get; set; } = 0;

            public int Clean { get; set; } = 50;
            public int MaxClean { get; set; } = 100;
            public int WashCount { get; set; } = 0;

            public int Happy { get; set; } = 50;
            public int MaxHappy { get; set; } = 100;

            public int Age { get; set; } = 0;
            public int EveStep { get; set; } = 0;

            public int BadCount { get; set; } = 0;
            public bool RouteBad { get; set; } = false;
        }
        private static string docDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        private static DirectoryInfo dirInfo = Directory.CreateDirectory(Path.Combine(docDirectory, "DeskTama"));
        private static readonly string ProjectDirectory = dirInfo.FullName;
        public PetStatus status { get; set; } = new PetStatus();


        //----------------------------------------------
        private void ClampStats()
        {
            status.Hunger = Math.Clamp(status.Hunger, 0, status.MaxHunger);
            status.Fun = Math.Clamp(status.Fun, 0, status.MaxFun);
            status.Clean = Math.Clamp(status.Clean, 0, status.MaxClean);
            status.Happy = Math.Clamp(status.Happy, 0, status.MaxHappy);
        }
        //----------------------------------------------


        public void feed()
        {
            status.FeedCount++;
            if (status.Hunger < 20)
            {
                status.Hunger += 20;
                status.Happy += 15;
            }
            else if (status.Hunger < 60)
            {
                status.Hunger += 20;
                status.Happy += 5;
            }
            else if (status.Hunger < 80)
            {
                status.Hunger += 20;
            }
            else
            {
                status.Happy -= 10;
            }
            ClampStats();
        }

        public void play()
        {
            status.PlayCount++;
            if (status.Fun < 20)
            {
                status.Fun += 20;
                status.Happy += 15;
                status.Hunger -= 5;
                status.Clean -= 5;
            }
            else if (status.Fun < 60)
            {
                status.Fun += 20;
                status.Happy += 5;
                status.Hunger -= 5;
                status.Clean -= 5;
            }
            else if (status.Fun < 80)
            {
                status.Fun += 20;
                status.Hunger -= 5;
                status.Clean -= 5;
            }
            ClampStats();
        }

        public void wash()
        {
            status.WashCount++;
            if (status.Clean < 20)
            {
                status.Clean += 20;
                status.Happy += 15;
            }
            else if (status.Clean < 60)
            {
                status.Clean += 20;
                status.Happy += 5;
            }
            else if (status.Clean < 100)
            {
                status.Clean += 20;
            }
            ClampStats();
        }

        public void timeUpdate()
        {
            status.Age++;
            status.Hunger -= 2;
            status.Fun -= 3;
            status.Clean -= 2;

            if(status.Hunger < 20)
            {
                status.Happy -= 5;
            }
            else if (status.Hunger < 40)
            {
                status.Happy -= 2;
            }
            if (status.Fun < 20)
            {
                status.Happy -= 5;
            }
            else if (status.Fun < 40)
            {
                status.Happy -= 2;
            }
            if (status.Clean < 20)
            {
                status.Happy -= 5;
            }
            else if (status.Clean < 40)
            {
                status.Happy -= 2;
            }

            ClampStats();

            if(status.Happy < 20)
            {
                status.BadCount++;
            }
            else
            {
                status.BadCount = 0;
            }

            if(status.Age >= 30 && status.EveStep == 0)
            {
                if (status.BadCount >= 3)
                {
                    status.RouteBad = true;
                }
                status.EveStep = 1;
            }
            if (status.Age >= 60 && status.EveStep == 1)
            {
                status.EveStep = 2;
            }
        }

        public void Reset()
        {
            status = new PetStatus();
        }

        public void Save()
        {
            string statusOutput = "";
            statusOutput += "<PetStatus>\n";
            statusOutput += $"  <Pet>\n";
            statusOutput += $"    <Hunger>{status.Hunger}</Hunger>\n";
            statusOutput += $"    <MaxHunger>{status.MaxHunger}</MaxHunger>\n";
            statusOutput += $"    <FeedCount>{status.FeedCount}</FeedCount>\n";
            statusOutput += $"    <Fun>{status.Fun}</Fun>\n";
            statusOutput += $"    <MaxFun>{status.MaxFun}</MaxFun>\n";
            statusOutput += $"    <PlayCount>{status.PlayCount}</PlayCount>\n";
            statusOutput += $"    <Clean>{status.Clean}</Clean>\n";
            statusOutput += $"    <MaxClean>{status.MaxClean}</MaxClean>\n";
            statusOutput += $"    <WashCount>{status.WashCount}</WashCount>\n";
            statusOutput += $"    <Happy>{status.Happy}</Happy>\n";
            statusOutput += $"    <MaxHappy>{status.MaxHappy}</MaxHappy>\n";
            statusOutput += $"    <Age>{status.Age}</Age>\n";
            statusOutput += $"    <EveStep>{status.EveStep}</EveStep>\n";
            statusOutput += $"    <BadCount>{status.BadCount}</BadCount>\n";
            statusOutput += $"    <RouteBad>{status.RouteBad}</RouteBad>\n";
            statusOutput += $"  </Pet>\n";
            statusOutput += "</PetStatus>\n";
            File.WriteAllText(Path.Combine(ProjectDirectory, "Status.xml"), statusOutput);
        }

        public void Load()
        {
            try
            {
                string statusOutput = File.ReadAllText(Path.Combine(ProjectDirectory, "Status.xml"));
                XElement statusXElement = XElement.Parse(statusOutput);
                status = (from item in statusXElement.Descendants("Pet")
                          select new PetStatus()
                          {
                              Hunger = (int)item.Element("Hunger"),
                              MaxHunger = (int)item.Element("MaxHunger"),
                              Fun = (int)item.Element("Fun"),
                              MaxFun = (int)item.Element("MaxFun"),
                              Clean = (int)item.Element("Clean"),
                              MaxClean = (int)item.Element("MaxClean"),
                              Happy = (int)item.Element("Happy"),
                              MaxHappy = (int)item.Element("MaxHappy"),
                              Age = (int)item.Element("Age"),
                              EveStep = (int)item.Element("EveStep"),
                              RouteBad = (bool)item.Element("RouteBad")
                          }).FirstOrDefault();
            }
            catch (Exception ex)
            {
                Save();
            }
        }
    }
}