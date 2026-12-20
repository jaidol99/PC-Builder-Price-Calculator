#**PC Builder Price Calculator**
<img width="1133" height="550" alt="image" src="https://github.com/user-attachments/assets/d10db2da-781e-4d29-8209-a6d3110dd746" />

<img width="1136" height="552" alt="image" src="https://github.com/user-attachments/assets/0441cba6-5916-4b22-a7d6-f8e2067b0e88" />


# PC Builder

A Windows desktop app made with C# and Windows Forms that helps you plan a PC build component by component and see how much it will cost. You can save your build to a file and import it again later.

## Features

- **Add components** by category (CPU, Motherboard, RAM, GPU, Storage, Power Supply, Case, and more) with a name, price, and quantity
- **Live price computation**: each row shows its subtotal and the grand total updates automatically (in Philippine peso, ₱)
- **Remove unavailable parts**: select one or more rows and remove them if a component is out of stock; the total recalculates right away
- **Edit** price and quantity directly in the table
- **Save and import** your build as a `.pcbuild` file (JSON format)
- **Unsaved changes warning** before you start a new build, open another file, or close the app
- **Dark Mode** UI Dark mode for easy visualization
- **API Price Search** Market prices using serpapi
 <img width="1018" height="474" alt="image" src="https://github.com/user-attachments/assets/d29b008d-30d0-4239-9dbf-ef71e293e3ec" />



## Requirements

- Windows 10 or 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (to build from source)
- Visual Studio 2022 with the **.NET desktop development** workload (optional)
