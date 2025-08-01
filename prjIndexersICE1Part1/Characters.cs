using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prjIndexersICE1Part1
{
    public class Characters
    {
        int Hp;

        string Name, Class, Ults;



        public Characters(int Hp,string Name, string Class, string Ults)
        {

            this.Hp = Hp;

            this.Name = Name;

            this.Class = Class;

            this.Ults = Ults;
        }

        public object this[int index]
        {
            get
            {
                if (index == 0)
                    return this.Hp;
                else if (index == 1)
                    return this.Name;
                else if (index == 2)
                    return this.Class;
                else if (index == 3)
                    return this.Ults;
                return null;

            }
            set
            {
                if (index == 0)
                    this.Hp = (int)value;
                else if (index == 1)
                    this.Name = (string)value;
                else if (index == 2)
                    this.Class = (string)value;
                else if (index == 3)
                    this.Ults = (string)value;
            }
        }
        public object this[string attrName]

        {

            get

            {
                if (attrName == "Hp")

                    return this.Hp;

                else if (attrName == "Name")

                    return this.Name;

                else if (attrName == "Class")

                    return this.Class;

                else if (attrName == "Ults")

                    return this.Ults;

                return null;

            }
            set
            {
                if (attrName.ToLower().Equals("Hp"))

                    this.Hp = (int)value;

                else if (attrName.ToLower().Equals("Name"))

                    this.Name = (string)value;

                else if (attrName.ToLower().Equals("Class"))

                    this.Class = (string)value;

                else if (attrName.ToLower().Equals("Ults"))

                    this.Ults = (string)value;
            }
        }
    }
}

