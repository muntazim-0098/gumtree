using GumtreeDominatorCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GumtreeAUSCore.AusLibrary.Processor
{
    public interface IQueryProcessor
    {
        void Start(QueryInfo queryInfo);
    }
}
