using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Meta
{
    public class MenuItem
    {
        public enum Statuses : int
        {
            Selected,
            Focused,
            Disabled,
            None
        }

        public delegate void dNeedRedraw();
        public delegate void dEnter();

        public event dNeedRedraw NeedRedraw = null;
        public event dEnter Enter = null;

        private Statuses _status = Statuses.None;

        public string Name { get; private set; }

        public Statuses Status
        {
            get => _status;
            set
            {
                _status = value;
                NeedRedraw?.Invoke();
                if (_status == Statuses.Selected)
                    ProcessEnter();
            }
        }

        protected void CallEnterEvent()
        {
            Enter?.Invoke();
        }
        protected virtual void ProcessEnter()
        {
            CallEnterEvent();
        }


        public int Id { get; private set; }
        public MenuItem(int parId, string parName)
        {
            Id = parId;
            Name = parName;
            Status = Statuses.None;
        }
    }
}
