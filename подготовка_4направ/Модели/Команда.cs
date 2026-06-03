using System;

namespace МоеПриложение.Модели
{
    public class Команда
    {
        public long Номер { get; set; }
        public string ИмяОбъекта { get; set; }
        public string Направление { get; set; }
        public DateTime ВремяВыполнения { get; set; }
        public bool Успех { get; set; }
    }
}