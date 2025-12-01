using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Meta
{
    public class Rules
    {
        private static Rules _instance = null;
        public string Name { get; set; }
        public bool WithSounds { get; set; }
        public static Rules Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new Rules();
                return _instance;
            }
        }

    }
}
