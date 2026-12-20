# PC Builder

A Windows desktop app made with C# and Windows Forms that helps you plan a PC build component by component and see how much it will cost. You can save your build to a file and import it again later.

## Features

- **Add components** by category (CPU, Motherboard, RAM, GPU, Storage, Power Supply, Case, and more) with a name, price, and quantity
- **Live price computation**: each row shows its subtotal and the grand total updates automatically (in Philippine peso, ₱)
- **Remove unavailable parts**: select one or more rows and remove them if a component is out of stock; the total recalculates right away
- **Edit** price and quantity directly in the table
- **Search online prices**: look up a component and use a price found on online stores (via the SerpApi Google Shopping API)
- **Save and import** your build as a `.pcbuild` file (JSON format)
- **Dark mode**: switch with the **Dark Mode** button on the toolbar; your choice is remembered
- **Unsaved changes warning** before you start a new build, open another file, or close the app

## Requirements

- Windows 10 or 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (to build from source)
- Visual Studio 2022 with the **.NET desktop development** workload (optional)

## Getting Started

### Run from source

1. Clone the repository:

   ```bash
   git clone https://github.com/<your-username>/<your-repo>.git
   cd <your-repo>
   ```

2. Open `PcBuilder.sln` in Visual Studio 2022 and press **F5**,
   or run from the terminal:

   ```bash
   cd PcBuilder
   dotnet run
   ```

### Build an executable

Single-file `.exe` that runs on any 64-bit Windows PC (no .NET install needed):

```bash
dotnet publish PcBuilder/PcBuilder.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

The exe will be in `PcBuilder/bin/Release/net8.0-windows/win-x64/publish/`.

If you use a normal Release build instead (**Build > Build Solution** with the Release configuration), copy the whole `bin/Release/net8.0-windows/` folder, not just the exe. The other PC then needs the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0).

## How to Use

1. Type a **build name** at the top.
2. Choose a **category**, enter the component **name**, **price**, and **quantity**, then click **Add**.
3. Watch the **total** at the bottom update as you add parts.
4. If a part is out of stock, select its row and click **Remove Selected (out of stock)**.
5. Click **Save** or **Save As...** to store the build, and **Open / Import...** to load a saved one.

## Online Price Search (optional)

The app can look up component prices using [SerpApi](https://serpapi.com) (Google Shopping results).

1. Create a free SerpApi account and copy your API key (the free plan has a monthly search limit).
2. In the app, click **Price Search Settings...** and paste your key. Set the country code (`ph` for the Philippines).
3. Click **Search online price...**, search for a component, and select a result. The name and price fill in the form; pick a category and quantity, then click **Add**.

Your key is stored only on your own PC (`%AppData%\PcBuilder\settings.json`), never in the project files. Online prices are estimates and change often, and you can always edit the price yourself.

## Save File Format

Builds are saved as readable JSON:

```json
{
  "BuildName": "My PC Build",
  "Items": [
    { "Category": "CPU", "Name": "Ryzen 5 5600", "Price": 8500.00, "Quantity": 1 },
    { "Category": "RAM", "Name": "16GB DDR4 3200MHz", "Price": 2400.00, "Quantity": 2 }
  ]
}
```

## Project Structure

```
PcBuilder.sln
PcBuilder/
├── PcBuilder.csproj
├── Program.cs                    # App entry point
├── Models.cs                     # PartItem and BuildFile classes
├── MainForm.cs                   # Main window logic
├── MainForm.Designer.cs          # Main window layout (edit visually in Visual Studio)
├── PriceSearchForm.cs            # Price search dialog logic
├── PriceSearchForm.Designer.cs   # Price search dialog layout
├── SettingsForm.cs               # API key dialog logic
├── SettingsForm.Designer.cs      # API key dialog layout
├── PriceSearchService.cs         # Calls the SerpApi Google Shopping API
├── SettingsStore.cs              # Saves settings (API key, dark mode) locally
└── Theme.cs                      # Light and dark theme
```

All forms use the Windows Forms Designer: double-click a form (for example `MainForm.cs`) in Solution Explorer to edit it visually.

## Built With

- C# / .NET 8
- Windows Forms
- `System.Text.Json` for saving and loading builds
