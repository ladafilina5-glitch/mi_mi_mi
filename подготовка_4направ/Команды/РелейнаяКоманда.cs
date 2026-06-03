using System;
using System.Windows.Input;

namespace МоеПриложение.Команды
{
    public class РелейнаяКоманда : ICommand
    {
        private readonly Action<object> _выполнить;
        private readonly Func<object, bool> _можноВыполнить;

        public РелейнаяКоманда(Action<object> выполнить, Func<object, bool> можноВыполнить = null)
        {
            _выполнить = выполнить;
            _можноВыполнить = можноВыполнить;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object параметр)
        {
            return _можноВыполнить == null || _можноВыполнить(параметр);
        }

        public void Execute(object параметр)
        {
            _выполнить(параметр);
        }
    }
}