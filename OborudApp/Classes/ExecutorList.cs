using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OborudApp.Classes
{
    internal class ExecutorList
    {
        public static List<string> executorList {  get; set; }

        public static List<string> CreateNewExecutorList()
        {
            executorList = new List<string>();
            return executorList;
        }
    }
}
