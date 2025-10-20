using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    /// <summary>
    /// Интерфейс доменного объекта — обязует наличие свойства Id.
    /// </summary>
    public interface IDomainObject
    {
        Guid Id { get; set; }
    }
}
