using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HintaPalinta
{
    public class Gekkos
    {
        public string name { get; set; }
        public string weight { get; set; }

        public int age { get; set; }

        public override string ToString()
        {
            return $"A gekko neve: {name}\nA gekkó súlya: {weight}\nA gekko kora: {age}";
        }
    }
}
