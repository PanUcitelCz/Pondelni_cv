using System;                               // (Nepoužito; může zůstat – nevadí.)
using System.Collections.Generic;           // (Nepoužito; může zůstat.)
using System.ComponentModel;                // [Description] – lidský popisek enum položek pro UI.
using System.Linq;                          // (Nepoužito.)
using System.Text;                          // (Nepoužito.)
using System.Threading.Tasks;               // (Nepoužito.)

namespace DataEntity                         // Udržujeme enumy ve stejném namespace jako entity.
{
    public class Enums                       // „Držák“ – vnořené typy Enums.PaletaTyp, Enums.PaletaStav.
    {
        public enum PaletaTyp                // Typ palety – uloží se jako int, ale UI může číst [Description].
        {
            [Description("Malá")]            // Popisek pro zobrazení ve formuláři/ComboBoxu.
            Mala = 0,

            [Description("Velká")]
            Velka = 1,

            [Description("Dělená (pro tyčový materiál)")]
            Delena = 2
        }

        public enum PaletaStav               // Stav palety (workflow).
        {
            [Description("Zaskladněno")]
            Zaskladneno = 0,

            [Description("Vyskladněno")]
            Vyskladneno = 1,

            [Description("V dopravě")]
            Doprava = 2
        }
    }
}
