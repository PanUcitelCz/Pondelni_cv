using Microsoft.EntityFrameworkCore.Storage.ValueConversion; // (V tomto souboru se nevyužívá; může zůstat bez újmy.)
using PropertyChanged;                                       // Fody: INotifyPropertyChanged „nawire“ bez psaní boilerplate kódu.
using System;                                                // (Nepoužito; nevadí.)
using System.Collections.Generic;                            // (Nepoužito; nevadí.)
using System.Collections.ObjectModel;                        // Použito: kolekce pro navigaci (vhodná do WPF).
using System.ComponentModel.DataAnnotations;                 // [Key], [StringLength]
using System.ComponentModel.DataAnnotations.Schema;          // [Table]
using System.Linq;                                           // (Nepoužito; nevadí.)
using System.Text;                                           // (Nepoužito; nevadí.)
using System.Threading.Tasks;                                // (Nepoužito; nevadí.)

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface()]                   // Fody – automaticky doplní INotifyPropertyChanged.
    [Table("MerneJednotky")]                                // Název tabulky v DB (množné číslo).
    public class MernaJednotka : BaseModel                   // Dědí audit + konkurenci + validaci z BaseModel.
    {
        [Key]                                                // Primární klíč (INT IDENTITY).
        public int MernaJednotkaId { get; set; }

        [StringLength(50, ErrorMessage = "Popis maximálně na 50 znaků.")] // Omezení délky v DB i validace do UI.
        public string Popis { get; set; } = string.Empty;                               // Např. „ks“, „kg“, „m3“.

        public virtual ObservableCollection<Material> Materialy { get; set; } = null!; // Navigační kolekce 1:N na materiály.
                                                                              // 'virtual' + lazy loading: kolekce se načte při prvním přístupu.
                                                                              // ObservableCollection: WPF kolekce s notifikací změn.
    }
}
