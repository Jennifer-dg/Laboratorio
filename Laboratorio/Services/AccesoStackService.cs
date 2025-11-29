using Laboratorio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio.Services
{
    public class AccesoStackService
    {
        private Stack<Acceso> _stack;

        public AccesoStackService()
        {
            _stack = new Stack<Acceso>();
        }

        public void RegistrarEntrada(Acceso acceso)
        {
            _stack.Push(acceso);
        }

        public Acceso RegistrarSalida()
        {
            if (_stack.Count == 0)
                return null;

            return _stack.Pop();
        }

        public Acceso VerTope()
        {
            return _stack.Count > 0 ? _stack.Peek() : null;
        }

        public List<Acceso> ObtenerEstadoActual()
        {
            return new List<Acceso>(_stack);
        }
    }
}