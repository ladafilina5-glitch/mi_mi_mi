using System;

namespace МоеПриложение.Модели
{
    public class Объект
    {
        public int Номер { get; set; }
        public string Имя { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public DateTime ВремяПеремещения { get; set; }
        public string Направление { get; set; }
    }
}