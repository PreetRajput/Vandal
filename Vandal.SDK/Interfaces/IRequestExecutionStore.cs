using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Vandal.SDK.Models;

namespace Vandal.SDK.Interfaces
{
    public interface IRequestExecutionStore
    {
        public  Task SaveAsync(RequestExecution execution);
    }
}
