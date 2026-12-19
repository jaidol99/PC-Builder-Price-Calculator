#**PC Builder Price Calculator**
<img width="884" height="549" alt="image" src="https://github.com/user-attachments/assets/6739fa58-9761-4862-8fc7-66ab614dce61" />

# PC Builder

A Windows desktop app made with C# and Windows Forms that helps you plan a PC build component by component and see how much it will cost. You can save your build to a file and import it again later.

## Features

- **Add components** by category (CPU, Motherboard, RAM, GPU, Storage, Power Supply, Case, and more) with a name, price, and quantity
- **Live price computation**: each row shows its subtotal and the grand total updates automatically (in Philippine peso, ₱)
- **Remove unavailable parts**: select one or more rows and remove them if a component is out of stock; the total recalculates right away
- **Edit** price and quantity directly in the table
- **Save and import** your build as a `.pcbuild` file (JSON format)
- **Unsaved changes warning** before you start a new build, open another file, or close the app
  <img width="884" height="550" alt="image" src="https://github.com/user-attachments/assets/bba78ac5-76f8-40ee-bc92-9579e5103a4a" />


## Requirements

- Windows 10 or 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (to build from source)
- Visual Studio 2022 with the **.NET desktop development** workload (optional)
