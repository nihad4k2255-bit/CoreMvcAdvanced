using System.ComponentModel.DataAnnotations;

namespace CoreMvcAdvanced.Models
{

    public class Stclass
    {
        public int stId { get; set; }
        public string? stName { get; set; }
    }

    public class Dclass
    {
        public int dId { get; set; }
        public string? dName { get; set; }
    }

    public class CheckBoxListHelper
    {
        public string Value { get; set; }
        public string? Text { get; set; }
        public bool IsChecked { get; set; }
    }

    public class InsertCls
    {
        public int stId {  get; set; }
        public string? stName { get; set; }
        public int dId { get; set; }
        public string? dName { get; set; }
        public List<CheckBoxListHelper>? MyFavoriteQual {  get; set; }
        public string[]? selectedQual { get; set; }

        [Required(ErrorMessage ="***")]
        public string? sname { set; get; }
        [Range(20, 50, ErrorMessage ="Enter valid age")]
        public int sage { set; get; }
        public string? Gender { get; set; }
        public string? Qual { get; set; }
        public string? sphoto { set; get; }



    }
}
