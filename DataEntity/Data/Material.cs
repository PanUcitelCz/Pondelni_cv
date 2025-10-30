using System;                                         // Poskytuje typ DateTime pro vlastnost Datum.
using System.Collections.Generic;                     // (V tomto souboru se nepoužívá; nevadí, klidně může zůstat.)
using System.ComponentModel.DataAnnotations;          // Atributy validace (Key, Required, StringLength, Range).
using System.ComponentModel.DataAnnotations.Schema;   // Atributy mapování (Table, Column, ForeignKey).
using System.Linq;                                    // (Nepoužito zde; může zůstat kvůli konzistenci s ostatními.)
using System.Text;                                    // (Nepoužito; nevadí.)
using System.Threading.Tasks;                         // (Nepoužito; nevadí.)
using PropertyChanged;                                // Fody: automaticky přidá implementaci INotifyPropertyChanged.

namespace DataEntity                                  // Logický obor názvů pro datové entity a DbContext.
{
    [AddINotifyPropertyChangedInterface()]            // Fody „navlékne“ (weaving) INotifyPropertyChanged na celou třídu.
    [Table("Materialy")]                              // Explicitně pojmenuje tabulku v DB: dbo.Materialy.
    public class Material : BaseModel                 // DĚDÍ z BaseModel → automaticky má RowVersion a DatumVytvoreni
    {                                                 // a chová se podle IDataErrorInfo (validace pro WPF).

        [Key]                                         // Označení primárního klíče – EF z toho udělá IDENTITY (int).
        public int MaterialId { get; set; }

        [Required(ErrorMessage = "Název materiálu je povinné pole")] // NOT NULL v DB + text chyby pro WPF validaci.
        [StringLength(150, ErrorMessage = "Maximální délka je 150")] // DB bude NVARCHAR(150), delší řetězce neprojdou.
        public string Nazev { get; set; } = string.Empty;                           // Název materiálu – povinný údaj.

        [Required(ErrorMessage = "Pojistné množství je povinné pole")]        // NOT NULL v DB
        [Range(0, int.MaxValue, ErrorMessage = "Pojistné množství musí být kladné")] // Validace ≥ 0 (v UI i server-side).
        public int MnozPoj { get; set; } = 0;                                  // Pojistné (minimální) množství na skladě.

        [Required(ErrorMessage = "Množství do palety je povinné pole")]        // NOT NULL v DB
        [Range(0, int.MaxValue, ErrorMessage = "Množství do palety musí být kladné")] // Validace ≥ 0.
        public int MnozDoPal { get; set; } = 0;                                // Kapacita na jednu paletu (ks/kg/m3).

        [Column(TypeName = "date")]                          // V DB bude sloupec typu DATE (bez času).
        public DateTime Datum { get; set; } = DateTime.Now;   // Výchozí hodnota při vytvoření entity (dnešní datum).

        public string? Komentar { get; set; }                 // Poznámka – díky otazníku je povolené NULL (nullable).

        public int MernaJednotkaId { get; set; }              // Cizí klíč (FK) → odkaz na MerneJednotky.MernaJednotkaId.

        [ForeignKey(nameof(MernaJednotkaId))]                // Přiřazuje navigační vlastnost ke sloupci FK.
        public virtual MernaJednotka MernaJednotka { get; set; } = null!; // Navigace na související entitu.
                                                                 // 'virtual' umožní EF vytvořit proxy pro lazy loading
                                                                 // (vyžaduje balíček Proxies + UseLazyLoadingProxies v DbContextu).
    }
}
