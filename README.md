
# Sklad_2 — **WPF (.NET 9)** + **EF Core 9**  
**Kompletní, klikací, didaktický postup** + kód **bez komentářů** a **s komentáři (řádek‑po‑řádku)**  
> Verze končí u **migrace 005** (shodně s tím, co máte v projektu).

---

## 🧭 Obsah
1. [Co stavíme a proč](#co-stavíme-a-proč)  
2. [Předpoklady](#předpoklady)  
3. [Struktura řešení](#struktura-řešení)  
4. [Postup **krok‑za‑krokem** (klikací) – podle migrací 001 → 005](#postup-krok-za-krokem-klikací--podle-migrací-001--005)  
   - [Migrace 001 – `Materialy` (PK + `Nazev`)](#migrace-001--materialy-pk--nazev)  
   - [Migrace 002 – rozšíření `Material`](#migrace-002--rozšíření-material)  
   - [Migrace 003 – `MernaJednotka` + FK](#migrace-003--merna-jednotka--fk)  
   - [Migrace 004 – rename + `Komentar` nullable](#migrace-004--rename--komentar-nullable)  
   - [Migrace 005 – audit + konkurence](#migrace-005--audit--konkurence)  
5. [Bonus: WPF UI (DataGrid + CRUD) – kód + komentáře](#bonus-wpf-ui-datagrid--crud--kód--komentáře)  
6. [Co jsou **migrace** (vysvětlení pro studenty)](#co-jsou-migrace-vysvětlení-pro-studenty)  
7. [Zobrazení databáze ve Visual Studiu (klikací)](#zobrazení-databáze-ve-visual-studiu-klikací)  
8. [Schéma databáze po 005 + vysvětlení](#schéma-databáze-po-005--vysvětlení)  
9. [Návrh rozšíření: tabulka `Sklad` (jen návrh)](#návrh-rozšíření-tabulka-sklad-jen-návrh)  
10. [Troubleshooting](#troubleshooting)

---

## Co stavíme a proč
- **WPF aplikace** `Sklad_2` (UI) a **knihovna** `DataEntity` (entity, `DbContext`, migrace).  
- Databáze: **SQL Server LocalDB** (`(localdb)\MSSQLLocalDB`), katalog např. `Sklad2025`.  
- Postup kopíruje **evoluci modelu** přes **migrace 001 → 005** (přesně jako v původním projektu).  

---

## Předpoklady
- **Visual Studio 2022** (17.14+): `Help → About`.  
- **.NET SDK 9** (při zakládání projektu musí jít zvolit `.NET 9.0`).  
- **SQL Server LocalDB**: `View → SQL Server Object Explorer` vidíš `(localdb)\MSSQLLocalDB`.

---

## Struktura řešení
```
Sklad_2/            (WPF, startup, .NET 9.0-windows)
DataEntity/         (Class Library, .NET 9.0 — entity, DbContext, migrace)
```

> **Důležité:** Pro běh příkazů migrací (`Add-Migration`, `Update-Database`) mít v **startup projektu** (`Sklad_2`) nainstalováno `Microsoft.EntityFrameworkCore.Design`.

---

## Postup **krok‑za‑krokem** (klikací) – podle migrací **001 → 005**

### Společná příprava (uděláš na začátku)
1. **File → New → Project…** → **WPF App (.NET)** → **Name:** `Sklad_2` → **.NET 9.0 (Windows)** → **Create**.  
2. **Solution Explorer** → **Add → New Project…** → **Class Library (.NET)** → **Name:** `DataEntity` → **Create**.  
3. **Sklad_2 → Add → Project Reference…** → zaškrtni `DataEntity` → **OK**.  
4. **Sklad_2 → Set as Startup Project**.  
5. **NuGet balíčky**:  
   - Do **DataEntity**: `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Proxies`, `Microsoft.EntityFrameworkCore.Tools`, `Fody`, `PropertyChanged.Fody`.  
   - Do **Sklad_2 (startup)**: `Microsoft.EntityFrameworkCore.Design`.  
6. V **DataEntity** přidej soubor `FodyWeavers.xml` s obsahem:
   ```xml
   <Weavers>
     <PropertyChanged />
   </Weavers>
   ```
7. **Package Manager Console** (PMC): `Tools → NuGet Package Manager → Package Manager Console`  
   - Vpravo nahoře **Default project:** `DataEntity`.  
   - Startup projekt je **Sklad_2** (v Solution Exploreru tučně).

---

### Migrace 001 — `Materialy` (PK + `Nazev`)

**Co děláme:** připravíme minimální entitu `Material` (PK `MaterialId`, `Nazev`), `DbContext` a vytvoříme **první migraci**.

#### Kód (bez komentářů)
**`DataEntity/Data/Material.cs`**
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PropertyChanged;

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface()]
    [Table("Materialy")]
    public class Material
    {
        [Key]
        public int MaterialId { get; set; }

        [Required, StringLength(150)]
        public string Nazev { get; set; }
    }
}
```

**`DataEntity/SkladContext.cs`**
```csharp
using Microsoft.EntityFrameworkCore;

namespace DataEntity
{
    public class SkladContext : DbContext
    {
        public DbSet<Material> Materialy { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=(localdb)\\MSSQLLocalDB;" +
                    "Initial Catalog=Sklad2025;" +
                    "Integrated Security=True;" +
                    "TrustServerCertificate=True")
                .UseLazyLoadingProxies();
            }
        }
    }
}
```

#### Kód (s **řádkovými komentáři**)
**`DataEntity/Data/Material.cs`**
```csharp
using System.ComponentModel.DataAnnotations;       // Validace/omezení (Required, StringLength)
using System.ComponentModel.DataAnnotations.Schema; // Mapování na tabulku/typy
using PropertyChanged;                              // Fody: automaticky vygeneruje INotifyPropertyChanged

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface()]          // UI se samo překreslí při změně vlastností
    [Table("Materialy")]                            // Název SQL tabulky = "Materialy"
    public class Material                           // Zatím BEZ dědění (BaseModel přidáme až v 005)
    {
        [Key]                                       // Primární klíč (IDENTITY INT)
        public int MaterialId { get; set; }

        [Required, StringLength(150)]               // NOT NULL, max 150 znaků
        public string Nazev { get; set; }
    }
}
```

**`DataEntity/SkladContext.cs`**
```csharp
using Microsoft.EntityFrameworkCore;                // EF Core základ

namespace DataEntity
{
    public class SkladContext : DbContext           // Jednotka práce s DB (ORM kontext)
    {
        public DbSet<Material> Materialy { get; set; } // Jedna tabulka = jedna kolekce

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)       // Když nenastaveno DI/konfigurací
            {
                optionsBuilder.UseSqlServer(       // Připojení na LocalDB
                    "Data Source=(localdb)\\MSSQLLocalDB;" +
                    "Initial Catalog=Sklad2025;" +
                    "Integrated Security=True;" +
                    "TrustServerCertificate=True")
                .UseLazyLoadingProxies();           // Lazy loading (hodí se později u navigací)
            }
        }
    }
}
```

#### Vytvoření migrace 001 (klikací + příkaz)
- **PMC:** (Default project = `DataEntity`, Startup = `Sklad_2`)
```powershell
Add-Migration 001_Initial -Project DataEntity -StartupProject Sklad_2
Update-Database -Project DataEntity -StartupProject Sklad_2
```
> V DB vznikne tabulka **`Materialy`** s `MaterialId` a `Nazev`.

---

### Migrace 002 — rozšíření `Material`

**Co děláme:** přidáme sloupce `MnozPoj`, `MnozDoPal`, `Datum (date)`, `Komentar` (*zatím* **NOT NULL**).

#### Kód (bez komentářů)
**`DataEntity/Data/Material.cs` (aktualizace)**  
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PropertyChanged;

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface()]
    [Table("Materialy")]
    public class Material
    {
        [Key] public int MaterialId { get; set; }

        [Required, StringLength(150)]
        public string Nazev { get; set; }

        [Required, Range(0, int.MaxValue)]
        public int MnozPoj { get; set; } = 0;

        [Required, Range(0, int.MaxValue)]
        public int MnozDoPal { get; set; } = 0;

        [Column(TypeName = "date")]
        public DateTime Datum { get; set; } = DateTime.Now;

        public string Komentar { get; set; }  // v této fázi ještě **není** nullable
    }
}
```

#### Kód (s komentáři)
```csharp
using System;                                      // DateTime
using System.ComponentModel.DataAnnotations;       // Required, Range, StringLength
using System.ComponentModel.DataAnnotations.Schema;// Column(TypeName="date")
using PropertyChanged;                             // Fody (INotifyPropertyChanged)

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface()]
    [Table("Materialy")]
    public class Material
    {
        [Key] public int MaterialId { get; set; }  // PK

        [Required, StringLength(150)]              // NOT NULL, max 150
        public string Nazev { get; set; }

        [Required, Range(0, int.MaxValue)]         // INT >= 0
        public int MnozPoj { get; set; } = 0;

        [Required, Range(0, int.MaxValue)]         // INT >= 0
        public int MnozDoPal { get; set; } = 0;

        [Column(TypeName = "date")]                // SQL typ: DATE (bez času)
        public DateTime Datum { get; set; } = DateTime.Now;

        public string Komentar { get; set; }       // ještě NOT NULL (nullable změníme v 004)
    }
}
```

#### Vytvoření migrace 002
```powershell
Add-Migration 002 -Project DataEntity -StartupProject Sklad_2
Update-Database -Project DataEntity -StartupProject Sklad_2
```
> Do `Materialy` přibyde `MnozPoj`, `MnozDoPal`, `Datum`, `Komentar` (**NOT NULL**).

---

### Migrace 003 — `MernaJednotka` + FK

**Co děláme:** přidáme entitu `MernaJednotka` (tabulka **singulár** `MernaJednotka`), do `Material` přidáme `MernaJednotkaId` + navigaci a do `SkladContext` přidáme `DbSet<MernaJednotka>`.

#### Kód (bez komentářů)
**`DataEntity/Data/MernaJednotka.cs`**
```csharp
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PropertyChanged;

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface()]
    [Table("MernaJednotka")]
    public class MernaJednotka
    {
        [Key] public int MernaJednotkaId { get; set; }

        [StringLength(50)]
        public string Popis { get; set; }

        public virtual ObservableCollection<Material> Materialy { get; set; }
    }
}
```

**`DataEntity/Data/Material.cs` (doplnění FK)**
```csharp
// ... (ostatní vlastnosti beze změny z 002)
public int MernaJednotkaId { get; set; }

[ForeignKey(nameof(MernaJednotkaId))]
public virtual MernaJednotka MernaJednotka { get; set; }
```

**`DataEntity/SkladContext.cs` (doplnění DbSetu)**
```csharp
public DbSet<MernaJednotka> MerneJednotky { get; set; }
```

#### Kód (s komentáři)
**`DataEntity/Data/MernaJednotka.cs`**
```csharp
using System.Collections.ObjectModel;               // Kolekce vhodná pro UI (notifikace změn)
using System.ComponentModel.DataAnnotations;        // [Key], [StringLength]
using System.ComponentModel.DataAnnotations.Schema; // [Table]
using PropertyChanged;                              // Fody

namespace DataEntity
{
    [AddINotifyPropertyChangedInterface()]
    [Table("MernaJednotka")]                        // ZÁMĚRNĚ singulár (v 004 přejmenujeme)
    public class MernaJednotka
    {
        [Key] public int MernaJednotkaId { get; set; }

        [StringLength(50)]                          // max 50 znaků
        public string Popis { get; set; }

        public virtual ObservableCollection<Material> Materialy { get; set; } // navigace (1:N)
    }
}
```

**`DataEntity/Data/Material.cs` (FK)**
```csharp
public int MernaJednotkaId { get; set; }           // cizí klíč

[ForeignKey(nameof(MernaJednotkaId))]               // mapování FK
public virtual MernaJednotka MernaJednotka { get; set; } // navigace na jednotku
```

**`DataEntity/SkladContext.cs`**
```csharp
public DbSet<MernaJednotka> MerneJednotky { get; set; } // nová tabulka v kontextu
```

#### Vytvoření migrace 003
```powershell
Add-Migration 003 -Project DataEntity -StartupProject Sklad_2
Update-Database -Project DataEntity -StartupProject Sklad_2
```
> Vznikne tabulka **`MernaJednotka`**, do `Materialy` přibude `MernaJednotkaId` + FK + index.

---

### Migrace 004 — rename + `Komentar` **nullable**

**Co děláme:** přejmenujeme tabulku `MernaJednotka` na **`MerneJednotky`** a změníme `Material.Komentar` na **nullable**.

#### Kód (bez komentářů)
**`DataEntity/Data/MernaJednotka.cs` (jen `[Table]`)**
```csharp
[Table("MerneJednotky")]
public class MernaJednotka
{
    // ...
}
```

**`DataEntity/Data/Material.cs` (změna `Komentar`)**
```csharp
public string? Komentar { get; set; } // teď už nullable
```

#### Kód (s komentáři)
```csharp
[Table("MerneJednotky")]   // plural → migrace provede RENAME tabulky
public class MernaJednotka { /* ... */ }

public string? Komentar { get; set; } // NULL povolen → migrace změní sloupec na NULL
```

#### Vytvoření migrace 004
```powershell
Add-Migration 004 -Project DataEntity -StartupProject Sklad_2
Update-Database -Project DataEntity -StartupProject Sklad_2
```
> Tabulka se **přejmenuje** a `Komentar` v `Materialy` se stane **NULL**.

---

### Migrace 005 — audit + konkurence

**Co děláme:** přidáme **`BaseModel`** (s `RowVersion` + `DatumVytvoreni`) a necháme **`Material`** i **`MernaJednotka`** **dědit** z `BaseModel`.

#### Kód (bez komentářů)
**`DataEntity/Data/Base/BaseModel.cs`**
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace DataEntity
{
    public abstract class BaseModel : IDataErrorInfo
    {
        string IDataErrorInfo.Error
        {
            get { throw new NotSupportedException("IDataErrorInfo.Error is not supported, use IDataErrorInfo.this[propertyName] instead."); }
        }

        string IDataErrorInfo.this[string propertyName]
        {
            get { return OnValidate(propertyName); }
        }

        protected virtual string OnValidate(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                throw new ArgumentException("Invalid property name", propertyName);

            string error = string.Empty;
            var value = this.GetType().GetProperty(propertyName).GetValue(this, null);
            var results = new List<ValidationResult>(1);
            var context = new ValidationContext(this, null, null) { MemberName = propertyName };
            var result = Validator.TryValidateProperty(value, context, results);
            if (!result) error = results.First().ErrorMessage;
            return error;
        }

        [Timestamp]
        public byte[] RowVersion { get; set; }

        public DateTime DatumVytvoreni { get; set; } = DateTime.Now;
    }
}
```

**`DataEntity/Data/Material.cs` (dědění)**
```csharp
public class Material : BaseModel
{
    // ... beze změny vlastností (už z 004)
}
```

**`DataEntity/Data/MernaJednotka.cs` (dědění)**
```csharp
public class MernaJednotka : BaseModel
{
    // ... beze změny vlastností (už z 004)
}
```

#### Kód (s komentáři)
**`DataEntity/Data/Base/BaseModel.cs`**
```csharp
using System;                                     // DateTime, výjimky
using System.Collections.Generic;                 // List<ValidationResult>
using System.ComponentModel;                      // IDataErrorInfo (WPF validace)
using System.ComponentModel.DataAnnotations;      // Required, StringLength, Range...
using System.Linq;                                // First()

namespace DataEntity
{
    public abstract class BaseModel : IDataErrorInfo // Abstraktní: entita ji dědí, sama se neinstancuje
    {
        // WPF zpravidla používá indexer níže; tady výslovně říkáme "nepoužívat"
        string IDataErrorInfo.Error
        {
            get { throw new NotSupportedException("IDataErrorInfo.Error is not supported, use IDataErrorInfo.this[propertyName] instead."); }
        }

        // Sem se WPF ptá při validaci konkrétní vlastnosti (binding → ValidatesOnDataErrors=True)
        string IDataErrorInfo.this[string propertyName]
        {
            get { return OnValidate(propertyName); }
        }

        // Vezme jméno vlastnosti, přes reflexi si vyzvedne hodnotu a spustí DataAnnotations validaci
        protected virtual string OnValidate(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                throw new ArgumentException("Invalid property name", propertyName);

            string error = string.Empty;
            var value = this.GetType().GetProperty(propertyName).GetValue(this, null);
            var results = new List<ValidationResult>(1);
            var context = new ValidationContext(this, null, null) { MemberName = propertyName };
            var result = Validator.TryValidateProperty(value, context, results);
            if (!result) error = results.First().ErrorMessage; // první nalezená chyba
            return error;                                      // prázdný string = OK
        }

        [Timestamp]                          // EF mapuje na SQL rowversion (concurrency token)
        public byte[] RowVersion { get; set; }

        public DateTime DatumVytvoreni { get; set; } = DateTime.Now; // jednoduchý audit
    }
}
```

#### Vytvoření migrace 005
```powershell
Add-Migration 005 -Project DataEntity -StartupProject Sklad_2
Update-Database -Project DataEntity -StartupProject Sklad_2
```
> Do obou tabulek přibude `DatumVytvoreni (datetime2)` a `RowVersion (rowversion, concurrency)`.

---

## Bonus: WPF UI (DataGrid + CRUD) – kód + komentáře

> Tohle není součást schématických migrací, ale je to **klikací ukázka** práce s daty.

**`Sklad_2/MainWindow.xaml` (bez komentářů)**
```xml
<Window x:Class="Sklad_2.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Sklad 2" Height="560" Width="980">
    <DockPanel Margin="12">
        <StackPanel DockPanel.Dock="Bottom" Orientation="Horizontal" HorizontalAlignment="Right" Margin="0,8,0,0">
            <Button Name="BtnAdd" Click="BtnAdd_Click" Padding="16,6">Přidat</Button>
            <Button Name="BtnDelete" Click="BtnDelete_Click" Padding="16,6" Margin="8,0,0,0">Smazat</Button>
            <Button Name="BtnReload" Click="BtnReload_Click" Padding="16,6" Margin="8,0,0,0">Obnovit</Button>
            <Button Name="BtnSave" Click="BtnSave_Click" Padding="16,6" Margin="8,0,0,0">Uložit</Button>
        </StackPanel>

        <DataGrid Name="MaterialGrid"
                  ItemsSource="{Binding Materialy}"
                  AutoGenerateColumns="False"
                  CanUserAddRows="True"
                  IsReadOnly="False">
            <DataGrid.Columns>
                <DataGridTextColumn Header="Název" Binding="{Binding Nazev, Mode=TwoWay, ValidatesOnDataErrors=True, UpdateSourceTrigger=PropertyChanged}" Width="2*"/>
                <DataGridTextColumn Header="Pojistné" Binding="{Binding MnozPoj, Mode=TwoWay}" Width="*"/>
                <DataGridTextColumn Header="Do palety" Binding="{Binding MnozDoPal, Mode=TwoWay}" Width="*"/>
                <DataGridTextColumn Header="Datum" Binding="{Binding Datum, Mode=TwoWay}" Width="*"/>
                <DataGridComboBoxColumn Header="MJ"
                    SelectedValueBinding="{Binding MernaJednotkaId, Mode=TwoWay}"
                    SelectedValuePath="MernaJednotkaId"
                    DisplayMemberPath="Popis"
                    ItemsSource="{Binding DataContext.MerneJednotky, RelativeSource={RelativeSource AncestorType=Window}}"
                    Width="*"/>
                <DataGridTextColumn Header="Komentář" Binding="{Binding Komentar, Mode=TwoWay}" Width="2*"/>
            </DataGrid.Columns>
        </DataGrid>
    </DockPanel>
</Window>
```

**`Sklad_2/MainWindow.xaml` (s komentáři)**  
```xml
<!-- Hlavní okno WPF aplikace -->
<Window x:Class="Sklad_2.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Sklad 2" Height="560" Width="980">
    <!-- DockPanel: nahoře/dole panely, uprostřed DataGrid -->
    <DockPanel Margin="12">
        <!-- Spodní lišta s tlačítky -->
        <StackPanel DockPanel.Dock="Bottom" Orientation="Horizontal" HorizontalAlignment="Right" Margin="0,8,0,0">
            <Button Name="BtnAdd" Click="BtnAdd_Click" Padding="16,6">Přidat</Button>
            <Button Name="BtnDelete" Click="BtnDelete_Click" Padding="16,6" Margin="8,0,0,0">Smazat</Button>
            <Button Name="BtnReload" Click="BtnReload_Click" Padding="16,6" Margin="8,0,0,0">Obnovit</Button>
            <Button Name="BtnSave" Click="BtnSave_Click" Padding="16,6" Margin="8,0,0,0">Uložit</Button>
        </StackPanel>

        <!-- DataGrid: ručně definované sloupce -->
        <DataGrid Name="MaterialGrid"
                  ItemsSource="{Binding Materialy}"
                  AutoGenerateColumns="False"
                  CanUserAddRows="True"
                  IsReadOnly="False">
            <DataGrid.Columns>
                <!-- Validace jede přes IDataErrorInfo v BaseModel (ValidatesOnDataErrors=True) -->
                <DataGridTextColumn Header="Název"
                    Binding="{Binding Nazev, Mode=TwoWay, ValidatesOnDataErrors=True, UpdateSourceTrigger=PropertyChanged}" Width="2*"/>
                <DataGridTextColumn Header="Pojistné" Binding="{Binding MnozPoj, Mode=TwoWay}" Width="*"/>
                <DataGridTextColumn Header="Do palety" Binding="{Binding MnozDoPal, Mode=TwoWay}" Width="*"/>
                <DataGridTextColumn Header="Datum" Binding="{Binding Datum, Mode=TwoWay}" Width="*"/>
                <!-- ComboBox sloupec pro měrnou jednotku -->
                <DataGridComboBoxColumn Header="MJ"
                    SelectedValueBinding="{Binding MernaJednotkaId, Mode=TwoWay}"
                    SelectedValuePath="MernaJednotkaId"
                    DisplayMemberPath="Popis"
                    ItemsSource="{Binding DataContext.MerneJednotky, RelativeSource={RelativeSource AncestorType=Window}}"
                    Width="*"/>
                <DataGridTextColumn Header="Komentář" Binding="{Binding Komentar, Mode=TwoWay}" Width="2*"/>
            </DataGrid.Columns>
        </DataGrid>
    </DockPanel>
</Window>
```

**`Sklad_2/MainWindow.xaml.cs` (bez komentářů)**
```csharp
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using DataEntity;
using Microsoft.EntityFrameworkCore;

namespace Sklad_2
{
    public partial class MainWindow : Window
    {
        private readonly SkladContext _db = new();
        public ObservableCollection<Material> Materialy { get; } = new();
        public ObservableCollection<MernaJednotka> MerneJednotky { get; } = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            NactiVse();
        }

        private void NactiVse()
        {
            Materialy.Clear();
            MerneJednotky.Clear();
            foreach (var u in _db.MerneJednotky.OrderBy(x => x.Popis).ToList())
                MerneJednotky.Add(u);
            foreach (var m in _db.Materialy.OrderBy(x => x.Nazev).ToList())
                Materialy.Add(m);
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var defaultMjId = MerneJednotky.FirstOrDefault()?.MernaJednotkaId ?? 0;
            var novy = new Material
            {
                Nazev = "Nový materiál",
                MnozPoj = 0,
                MnozDoPal = 0,
                Datum = System.DateTime.Today,
                MernaJednotkaId = defaultMjId
            };
            _db.Materialy.Add(novy);
            Materialy.Add(novy);
            MaterialGrid.SelectedItem = novy;
            MaterialGrid.ScrollIntoView(novy);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MaterialGrid.SelectedItem is Material m)
            {
                if (MessageBox.Show($"Smazat „{m.Nazev}“?", "Potvrzení",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _db.Remove(m);
                    Materialy.Remove(m);
                }
            }
        }

        private void BtnReload_Click(object sender, RoutedEventArgs e)
        {
            foreach (var entry in _db.ChangeTracker.Entries().ToList())
                entry.Reload();
            NactiVse();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _db.SaveChanges();
                MessageBox.Show("Uloženo.", "OK");
            }
            catch (DbUpdateConcurrencyException)
            {
                MessageBox.Show("Konflikt (RowVersion) – data změnil někdo jiný.",
                    "Konkurence", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
```

**`Sklad_2/MainWindow.xaml.cs` (s komentáři)**
```csharp
using System.Collections.ObjectModel; // Kolekce pro UI (notifikace změn).
using System.Linq;                    // LINQ (OrderBy, ToList)
using System.Windows;                 // WPF Window, MessageBox
using DataEntity;                     // Entity + SkladContext
using Microsoft.EntityFrameworkCore;  // DbUpdateConcurrencyException

namespace Sklad_2
{
    public partial class MainWindow : Window
    {
        private readonly SkladContext _db = new(); // DbContext – přístup do databáze.
        public ObservableCollection<Material> Materialy { get; } = new();        // Data pro DataGrid.
        public ObservableCollection<MernaJednotka> MerneJednotky { get; } = new(); // Pro ComboBox ve sloupci MJ.

        public MainWindow()
        {
            InitializeComponent();  // Inicializace XAML komponent.
            DataContext = this;     // Umožní bindovat v XAMLu přímo na vlastnosti této třídy.
            NactiVse();             // Po startu načteme data.
        }

        private void NactiVse()
        {
            Materialy.Clear();
            MerneJednotky.Clear();

            // Načtení měrných jednotek (nejdřív, ať má ComboBox hodnoty)
            foreach (var u in _db.MerneJednotky.OrderBy(x => x.Popis).ToList())
                MerneJednotky.Add(u);

            // Načtení materiálů
            foreach (var m in _db.Materialy.OrderBy(x => x.Nazev).ToList())
                Materialy.Add(m);
        }

        // Přidá nový materiál (rychlá demonstrace CRUD)
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var defaultMjId = MerneJednotky.FirstOrDefault()?.MernaJednotkaId ?? 0;
            var novy = new Material
            {
                Nazev = "Nový materiál",
                MnozPoj = 0,
                MnozDoPal = 0,
                Datum = System.DateTime.Today,
                MernaJednotkaId = defaultMjId
            };
            _db.Materialy.Add(novy);    // Zařadíme k INSERTu
            Materialy.Add(novy);        // A hned ukážeme v UI
            MaterialGrid.SelectedItem = novy;
            MaterialGrid.ScrollIntoView(novy);
        }

        // Smaže vybraný materiál
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (MaterialGrid.SelectedItem is Material m)
            {
                if (MessageBox.Show($"Smazat „{m.Nazev}“?", "Potvrzení",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _db.Remove(m);       // Označí v EF pro DELETE
                    Materialy.Remove(m); // A hned odebere z UI
                }
            }
        }

        // Obnoví data (zahodí neuložené změny a načte z DB)
        private void BtnReload_Click(object sender, RoutedEventArgs e)
        {
            foreach (var entry in _db.ChangeTracker.Entries().ToList())
                entry.Reload();
            NactiVse();
        }

        // Uloží změny do DB (INSERT/UPDATE/DELETE)
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _db.SaveChanges();
                MessageBox.Show("Uloženo.", "OK");
            }
            catch (DbUpdateConcurrencyException)
            {
                // Pokud RowVersion nesedí — záznam někdo mezitím změnil.
                MessageBox.Show("Konflikt (RowVersion) – data změnil někdo jiný.",
                    "Konkurence", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
```

---

## Co jsou **migrace** (vysvětlení pro studenty)
- **Migrace** = verze schématu databáze uložené v C# souborech (metody `Up()`/`Down()`).  
- **`Add-Migration`** porovná **aktuální C# model** (`DbContext`+entity) a **poslední snapshot** a vygeneruje změny.  
- **`Update-Database`** aplikue (nebo revertuje) migrace v DB (tabulka `__EFMigrationsHistory`).  
- **Proč je to super?** Máme **historii** změn, **opakovatelný** postup pro všechny (dev/test/prod) a můžeme **dopředně i zpětně** měnit DB.

---

## Zobrazení databáze ve Visual Studiu (klikací)
1. **View → SQL Server Object Explorer (SSOX)**.  
2. **SQL Server → (localdb)\MSSQLLocalDB → Databases**.  
3. Najdi **`Sklad2025`** → **Tables** → `dbo.MerneJednotky`, `dbo.Materialy` → pravým **View Data**.  
4. **New Query** nad DB:
```sql
SELECT TOP 100 * FROM dbo.MerneJednotky;
SELECT TOP 100 * FROM dbo.Materialy;
```

---

## Schéma databáze po 005 + vysvětlení

```
MerneJednotky
 ├─ MernaJednotkaId  (int, PK, identity)
 ├─ Popis            (nvarchar(50), NOT NULL)
 ├─ DatumVytvoreni   (datetime2, NOT NULL)
 └─ RowVersion       (rowversion, NOT NULL, concurrency)

Materialy
 ├─ MaterialId        (int, PK, identity)
 ├─ Nazev             (nvarchar(150), NOT NULL)
 ├─ MnozPoj           (int, NOT NULL)
 ├─ MnozDoPal         (int, NOT NULL)
 ├─ Datum             (date, NOT NULL)
 ├─ Komentar          (nvarchar(max), NULL)       ← změněno v 004
 ├─ MernaJednotkaId   (int, NOT NULL, FK → MerneJednotky.MernaJednotkaId, ON DELETE CASCADE)
 ├─ DatumVytvoreni    (datetime2, NOT NULL)
 └─ RowVersion        (rowversion, NOT NULL, concurrency)

Indexy:
 - IX_Materialy_MernaJednotkaId (na cizím klíči)
```

- **FK + ON DELETE CASCADE**: smazání jednotky smaže její materiály (v reálu lze často chtít `Restrict`).  
- **`RowVersion`**: sloupec pro **optimistickou konkurenci** – ochrana proti přepsání cizích změn.  
- **`date` vs `datetime2`**: `Datum` je čisté datum, `DatumVytvoreni` je datum‑čas (audit).

---

## Návrh rozšíření: tabulka `Sklad` (jen návrh)
```
Sklad
 ├─ SkladId          (int, PK, identity)
 ├─ MaterialId       (int, NOT NULL, FK → Materialy.MaterialId)
 ├─ Mnozstvi         (decimal(18,3), NOT NULL)
 ├─ PaletaCislo      (nvarchar(30), NULL)
 ├─ LokaceKod        (nvarchar(50), NULL)
 ├─ PaletaTyp        (int, NOT NULL)  -- mapuje na Enums.PaletaTyp
 ├─ PaletaStav       (int, NOT NULL)  -- mapuje na Enums.PaletaStav
 ├─ DatumPrijmu      (date, NOT NULL)
 ├─ DatumPoslPohybu  (datetime2, NOT NULL)
 ├─ DatumVytvoreni   (datetime2, NOT NULL)
 └─ RowVersion       (rowversion, NOT NULL)
Indexy: IX_Sklad_MaterialId, UX_Sklad_PaletaCislo (volitelně), IX_Sklad_LokaceKod.
```

---

## Troubleshooting
- **„Your startup project doesn’t reference Microsoft.EntityFrameworkCore.Design“**  
  → Nainstaluj `Microsoft.EntityFrameworkCore.Design` **do Sklad_2** (startup).  
- **„No migrations were found…“**  
  → Nejprve `Add-Migration`, pak `Update-Database`; v PMC mít **Default project = DataEntity**.  
- **Lazy loading nefunguje**  
  → Balíček `...Proxies` v DataEntity, `UseLazyLoadingProxies()` v `OnConfiguring`, navigace `virtual`.  
- **„Unable to create SkladContext…“**  
  → Zkontroluj connection string v `OnConfiguring`.


---

**KONEC** 🎓
