# Employee Data Management System

A robust, enterprise-ready web application built with **ASP.NET Core MVC** to manage internal corporate employee records. This system focuses on maintaining clean data entry architectures, optimal responsive layouts for both desktop and mobile devices, efficient server-side data partitioning, and strict cryptographic privacy for sensitive identification data.

---

## 🚀 Key Features

* **Complete CRUD Lifecycle**: Fully implemented Create, Read, Update, and Delete actions for employee records.
* **Layered Security for NIK (National ID)**: Implemented cryptographic protection for highly sensitive Personal Identifiable Information (PII) using a dual-layer hashing and encryption pipeline.
* **Reusable Component Architecture**: Built using decoupled Razor Partial Views (`_EmployeeForm.cshtml`) utilizing a state-based context manager (`create`, `edit`, `detail` modes) to eliminate redundant HTML code.
* **Advanced Data Filtering**: Combined multi-parameter filtering capable of querying data simultaneously via full 16-digit National Identification Numbers (NIK) and Full Names.
* **High-Performance Server-Side Pagination**: Implemented efficient dataset partitioning containing custom row-per-page selectors and instant dynamic page-jumping mechanisms.
* **Responsive CSS Grid Layout**: Adaptive layout that automatically wraps inputs to a single column on mobile viewports while preserving a symmetrical two-column architecture on wider screens.
* **Enhanced UX & Monospace Formatting**: Strict numerical layouts using monospace fonts for sensitive structural identifiers like NIK to maximize alignment precision and readability.

---

## 🔒 Data Privacy & Security Architecture (NIK Protection)

To comply with modern data privacy standards (such as GDPR / UU PDP) for handling sensitive Personal Identifiable Information (PII), the application implements a dual-layer cryptographic pipeline specifically for the National Identification Number (NIK):

```text
[Raw NIK Intake] 
       │
       ├──► Deterministic Hash (HMAC-SHA256) ──► Stored in 'NikHash' column (For Index Searching)
       │
       └──► Symmetric Encryption (AES-256) ──► Stored in 'EncryptedNik' column (For Read/Write)

```

### 1. Blind Indexing via Hashing (Deterministic Lookup)

* **Mechanism**: The raw NIK is passed through a keyed hash function (**HMAC-SHA256** using a secure consistent salt) to generate a unique, irreversible string stored in the `NikHash` column.
* **Purpose**: Standard encryption algorithms output different ciphertexts for the exact same plaintext due to random Initialization Vectors (IV), which completely breaks standard database indexing and exact-match lookups. Querying against the static `NikHash` blind index allows the system to perform instant server-side exact-match filtering without ever decrypting database rows in bulk, keeping queries highly optimized and secure.

### 2. Reversible Storage via Symmetric Encryption (AES-256-CBC)

* **Mechanism**: The raw NIK is encrypted using the industry-standard **AES-256-CBC** algorithm before being persisted to the storage engine, keeping the true value completely masked at rest.
* **Purpose**: Whenever an authorized operator opens the **Edit** or **Details** interface, the backend decrypts the payload on-the-fly back into its raw text format, presenting the original 16-digit identifier within the workspace seamlessly.

---

## 🛠️ Tech Stack & Dependencies

* **Backend Framework**: .NET 8.0 / 9.0 ASP.NET Core MVC
* **Database ORM**: Entity Framework Core
* **Database Provider**: SQLite / SQL Server (Configurable via context parameters)
* **Frontend Assets**: Bootstrap 5, Bootstrap Icons, SweetAlert2 (Dynamic deletion workflows), TomSelect (Searchable country dropdown)

---

## 📂 Project Structure Highlights

```text
├── Controllers/
│   └── EmployeeController.cs      # Core business logic, filtering, encryption, and pagination
├── ViewModels/
│   └── EmployeeFormViewModel.cs   # Form transfer object holding structural validation rules
├── Views/
│   └── Employee/
│       ├── Index.cshtml           # Paginated main table view with structural column freezing
│       ├── Create.cshtml          # Wrapper view injecting the shared form in "create" mode
│       ├── Edit.cshtml            # Wrapper view injecting the shared form in "edit" mode
│       ├── Details.cshtml         # Readonly wrapper view injecting the form in "detail" mode
│       └── _EmployeeForm.cshtml   # The state-controlled reusable responsive UI component
└── appsettings.json               # Global connection string environment parameters

```

---

## 💻 Installation and Setup

Follow these steps to configure and run the application locally on your machine.

### Prerequisite

Ensure you have the latest [.NET SDK](https://dotnet.microsoft.com/download) installed.

### 1. Clone the Repository

```bash
git clone [https://github.com/yourusername/EmployeeDataManagement.git](https://github.com/yourusername/EmployeeDataManagement.git)
cd EmployeeDataManagement

```

### 2. Configure the Connection String

Open `appsettings.json` and verify your database connection configuration.

For SQLite, it should look like this:

```json
"ConnectionStrings": {
  "EmployeeDataManagementContext": "Data Source=EmployeeDataManagement.db"
}

```

### 3. Run Database Migrations

Generate the local database schema using the Entity Framework Core CLI tool:

```bash
dotnet ef database update

```

*(If you do not have the EF tool installed globally, run `dotnet tool install --global dotnet-ef` first).*

### 4. Build and Run the Project

Compile the assets and spin up the local development server:

```bash
dotnet build
dotnet run

```

### 5. Access the Application

Open your browser and navigate to the local hosting address printed in your terminal (typically port 5143 or 5000):

```text
http://localhost:5143
