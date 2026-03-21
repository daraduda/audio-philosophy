using System;
using Model.Interfaces;

namespace Model
{
    public class HomeServiceButtons : IEntity
    {
        public int Id { get; set; }
        public int Order { get; set; }
        public string Reference { get; set; }
        public string Title_en { get; set; }
        public string Title_ru { get; set; }
        public string Name { get; set; }
        public string FileName { get; set; }
        public string HoverFileName { get; set; }
        public DateTime CreateDate { get; set; }
    }
}
