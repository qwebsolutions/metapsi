using System;

namespace Metapsi.Syntax
{
    public class ClientVar<T> : Var<T>, IClientVar
    {
        public ClientVar() { }

        public ClientVar(string name)
        {
            Name = name;
        }

        public string Name { get; set; }

        /// <summary>
        /// Used to support derived classes
        /// </summary>
        /// <param name="variable"></param>
        public ClientVar(IVariable variable)
        {
            Name = (variable as IClientVar).Name;
        }

        //internal string Name { get; set; }

        internal Type Type => typeof(T);
        internal AssignmentNode AssignmentNode { get; set; }

        public override Var<TOther> As<TOther>()
        {
            return new ClientVar<TOther>(this.Name);
        }
    }
}

