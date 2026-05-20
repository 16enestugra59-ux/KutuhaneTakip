# Library Management System

A comprehensive, responsive Library Management System built with **ASP.NET Core MVC** and **SQLite**. This system allows library staff to track book inventory, manage loans, and visualize data via an interactive dashboard. 

## Features

- **📚 Book Inventory Management**: Add, edit, and delete books. Tracks Total Stock and Available Stock automatically.
- **🔄 Loan Tracking**: Borrow and return books with real-time stock updates.
- **📊 Interactive Dashboard**: Visualizes data using **Chart.js**. Includes charts for:
  - Most Borrowed Books
  - Real-time Library Stock Status
- **📥 Data Export**: Export the Book Inventory to **Excel** or **PDF** with a single click using **DataTables**.
- **🎨 Modern UI**: Clean and responsive user interface powered by **Bootstrap 5** and **FontAwesome**.

## Screenshots

### 📊 Dashboard
*(Placeholder for Dashboard Screenshot - e.g. `screenshots/dashboard.png`)*
> The dashboard provides instant insights into library operations.

### 📚 Book Inventory & Export
*(Placeholder for Book List Screenshot - e.g. `screenshots/books-list.png`)*
> Easily manage books and export data to PDF or Excel.

### 🔄 Borrowing a Book
*(Placeholder for Borrowing Screenshot - e.g. `screenshots/borrow.png`)*
> Track borrower names and expected return dates.

## Technologies Used

- **Framework**: ASP.NET Core 8 MVC
- **Database**: SQLite & Entity Framework Core
- **Frontend**: HTML5, CSS3, Bootstrap 5
- **Icons**: FontAwesome 6
- **Data Visualization**: Chart.js
- **Data Grids & Export**: DataTables (with ExcelHtml5 & PdfHtml5 buttons)

## Installation & Setup

1. **Clone the repository:**
   ```bash
   git clone https://github.com/yourusername/LibraryManagementSystem.git
   cd LibraryManagementSystem
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Apply database migrations:**
   ```bash
   dotnet ef database update
   ```

4. **Run the application:**
   ```bash
   dotnet run
   ```

5. Open your browser and navigate to `http://localhost:5000` (or the port specified in your console).

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
