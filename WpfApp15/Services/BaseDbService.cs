using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp15.Models;

namespace WpfApp15.Services
{
    public class BaseDbService
    {
        private BaseDbService()
        {
            context = new Forrat15Context();
        }

        private static BaseDbService instance;
        public static BaseDbService Instance
        {
            get
            {
                if (instance == null)
                    instance = new BaseDbService();
                return instance;
            }
        }

        private Forrat15Context context;
        public Forrat15Context Context => context;
    }
}
