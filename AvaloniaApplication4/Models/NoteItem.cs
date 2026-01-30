using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
namespace AvaloniaApplication4.Models
{

    public class NoteItem
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Type { get; set; } = "";
        public string Content { get; set; } = "";
        public List<NoteItem> Children { get; set; } = new List<NoteItem>();

        [JsonIgnore]
        public bool HasChildren => Type =="Folder" && Children.Count > 0;

        [JsonIgnore]
        public string Icon => Type == "Folder" ? "📁" : "📄";

        [JsonIgnore]
        public bool IsFolder => Type == "Folder";

        [JsonIgnore]
        public string TypeString => Type.ToString(); // "Folder" или "Note"
    }
}
