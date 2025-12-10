using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telhai.CS.CsharpCourse.DesignPatterns.Composite
{
    class Composite : Component
    {
        protected List<Component> _children = new List<Component>();

        public override void Add(Component component)
        {
            this._children.Add(component);
        }

        public override string Operation()
        {
            throw new NotImplementedException();
        }

        public override void Remove(Component component)
        {
            this._children.Remove(component);
        }
    }
}
