using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using МоеПриложение.Модели;
using МоеПриложение.Команды;

namespace МоеПриложение.Представления
{
    public class ГлавноеОкноViewModel : INotifyPropertyChanged
    {
        private БазаДанных _бд;
        private Объект _выбранныйОбъект;
        private string _сообщение;

        public ObservableCollection<Объект> Объекты { get; set; }
        public ObservableCollection<Команда> История { get; set; }

        public Объект ВыбранныйОбъект
        {
            get => _выбранныйОбъект;
            set { _выбранныйОбъект = value; ОбновитьСвойство(); }
        }

        public string Сообщение
        {
            get => _сообщение;
            set { _сообщение = value; ОбновитьСвойство(); }
        }

        public ICommand Вверх { get; }
        public ICommand Вниз { get; }
        public ICommand Влево { get; }
        public ICommand Вправо { get; }
        public ICommand Добавить { get; }
        public ICommand Обновить { get; }

        public ГлавноеОкноViewModel()
        {
            _бд = new БазаДанных();
            Объекты = new ObservableCollection<Объект>();
            История = new ObservableCollection<Команда>();

            Вверх = new РелейнаяКоманда(_ => Двигать("Вверх"));
            Вниз = new РелейнаяКоманда(_ => Двигать("Вниз"));
            Влево = new РелейнаяКоманда(_ => Двигать("Влево"));
            Вправо = new РелейнаяКоманда(_ => Двигать("Вправо"));
            Добавить = new РелейнаяКоманда(_ => ДобавитьОбъект());
            Обновить = new РелейнаяКоманда(_ => ЗагрузитьДанные());

            ЗагрузитьДанные();
        }

        private void Двигать(string направление)
        {
            if (ВыбранныйОбъект == null)
            {
                Сообщение = "Сначала выбери объект!";
                return;
            }

            switch (направление)
            {
                case "Вверх": ВыбранныйОбъект.Y -= 10; break;
                case "Вниз": ВыбранныйОбъект.Y += 10; break;
                case "Влево": ВыбранныйОбъект.X -= 10; break;
                case "Вправо": ВыбранныйОбъект.X += 10; break;
            }

            ВыбранныйОбъект.ВремяПеремещения = DateTime.Now;
            ВыбранныйОбъект.Направление = направление;
            _бд.СохранитьОбъект(ВыбранныйОбъект);

            var запись = new Команда
            {
                ИмяОбъекта = ВыбранныйОбъект.Имя,
                Направление = направление,
                ВремяВыполнения = DateTime.Now,
                Успех = true
            };
            _бд.СохранитьКоманду(запись);

            Сообщение = $"Переместили {ВыбранныйОбъект.Имя} {направление}";
            ЗагрузитьИсторию();
            ОбновитьСвойство(nameof(Объекты));
        }

        private void ДобавитьОбъект()
        {
            var новый = new Объект
            {
                Имя = $"Объект {Объекты.Count + 1}",
                X = 100,
                Y = 100,
                ВремяПеремещения = DateTime.Now,
                Направление = "Нет"
            };
            _бд.СохранитьОбъект(новый);
            ЗагрузитьОбъекты();
            Сообщение = $"Добавили {новый.Имя}";
        }

        private void ЗагрузитьДанные()
        {
            ЗагрузитьОбъекты();
            ЗагрузитьИсторию();
        }

        private void ЗагрузитьОбъекты()
        {
            Объекты.Clear();
            foreach (var o in _бд.ЗагрузитьОбъекты())
                Объекты.Add(o);
        }

        private void ЗагрузитьИсторию()
        {
            История.Clear();
            foreach (var к in _бд.ЗагрузитьИсторию())
                История.Add(к);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void ОбновитьСвойство([CallerMemberName] string имя = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(имя));
        }
    }
}