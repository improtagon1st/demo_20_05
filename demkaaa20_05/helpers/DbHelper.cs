using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demkaaa20_05.helpers
{
    internal static class DbHelper
    {
        private static demo_20_05Entities _demo_20_05Entities;

        public static demo_20_05Entities GetContext()
        {
            if(_demo_20_05Entities == null)
            {
                _demo_20_05Entities = new demo_20_05Entities();
            }

            return _demo_20_05Entities;
        }
    }
}
